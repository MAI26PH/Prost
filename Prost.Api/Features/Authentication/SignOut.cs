using FluentValidation;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Prost.Api.Common.Claims;
using Prost.Api.Common.Http;
using Prost.Api.Common.Options;
using Prost.Api.Common.Routing;
using Prost.Api.Common.Services;
using Prost.Api.Data;
using Prost.Api.Domain.ErrorOr;
using ZiggyCreatures.Caching.Fusion;

namespace Prost.Api.Features.Authentication;

internal static class SignOut
{
    public sealed record Request(string RefreshToken);

    public sealed record Command(
        string RefreshToken
    ) : IRequest<ErrorOr<Nothing>>;

    public sealed class Endpoint :
        IEndpoint<AuthenticationEndpointConfiguration>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder builder) => builder
                .MapPost(
                    "sign-out",
                    async (
                        Request request,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await sender.Send(
                            new Command(request.RefreshToken),
                            cancellationToken);

                        return result.Match(
                            _ => Results.NoContent(),
                            ErrorResults.Problem);
                    })
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithName("SignOut");
    }

    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(c => c.RefreshToken).NotEmpty();
        }
    }

    public sealed class Handler(
        ProstDbContext context,
        IFusionCache cache,
        TimeProvider time,
        ITokenHasher tokenHasher,
        IOptions<JwtOptions> options
    ) : IRequestHandler<Command, ErrorOr<Nothing>>
    {
        public async ValueTask<ErrorOr<Nothing>> Handle(
            Command command,
            CancellationToken cancellationToken)
        {
            var tokenHash = tokenHasher.Hash(command.RefreshToken);

            var refreshToken = await context.RefreshTokens
                .Include(r => r.TokenFamily)
                .FirstOrDefaultAsync(
                    r => r.TokenHash == tokenHash,
                    cancellationToken);

            if (refreshToken is not { TokenFamily: var tokenFamily })
            {
                return Error.Nothing;
            }
            tokenFamily.Revoke(time.GetUtcNow());

            await context.SaveChangesAsync(cancellationToken);

            await cache.SetAsync(
                $"{TokenClaimNames.Tfi}:{tokenFamily.Id}:revoked",
                true,
                new FusionCacheEntryOptions(
                    TimeSpan.FromMinutes(
                        options.Value.ExpirationInMinutes)),
                cancellationToken);

            return Error.Nothing;
        }
    }
}
