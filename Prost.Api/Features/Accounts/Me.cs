using Mediator;
using Microsoft.EntityFrameworkCore;
using Prost.Api.Common.Claims;
using Prost.Api.Common.Http;
using Prost.Api.Common.Routing;
using Prost.Api.Data;
using Prost.Api.Domain.Entities;
using Prost.Api.Domain.ErrorOr;
using Prost.Api.Domain.Primitives;
using System.Security.Claims;
using ZiggyCreatures.Caching.Fusion;

namespace Prost.Api.Features.Accounts;

internal static class Me
{
    public sealed record Response(
        Guid Id,
        string Email,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt);

    public sealed record Query(
        Id<Account> AccountId
    ) : IRequest<ErrorOr<Response>>;

    public sealed class Endpoint :
        IEndpoint<AccountsEndpointConfiguration>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder builder) => builder
                .MapGet(
                    "me",
                    async (
                        ClaimsPrincipal principal,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await sender.Send(
                            new Query(Id<Account>.From(principal.Sub)),
                            cancellationToken);

                        return result.Match(
                            Results.Ok,
                            ErrorResults.Problem);
                    })
                .Produces<Response>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .RequireAuthorization()
                .WithName("Me");
    }

    private static class Errors
    {
        public static readonly Error NotFound = Error.NotFound(
            code: "Me.NotFound",
            description: "The account was not found.");
    }

    public sealed class Handler(
        ProstDbContext context,
        IFusionCache cache
    ) : IRequestHandler<Query, ErrorOr<Response>>
    {
        public async ValueTask<ErrorOr<Response>> Handle(
            Query query,
            CancellationToken cancellationToken)
        {
            var response = await cache.GetOrSetAsync(
                $"account:{query.AccountId}",
                ct => context.Accounts
                    .AsNoTracking()
                    .Where(a => a.Id == query.AccountId)
                    .Select(a => new Response(
                        Id: a.Id,
                        Email: a.Email,
                        CreatedAt: a.CreatedAt,
                        UpdatedAt: a.UpdatedAt))
                    .SingleOrDefaultAsync(ct),
                tags: [$"account:{query.AccountId}"],
                token: cancellationToken);

            return response switch
            {
                not null => response,
                null => Errors.NotFound
            };
        }
    }
}
