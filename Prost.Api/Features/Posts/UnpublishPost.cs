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

namespace Prost.Api.Features.Posts;

internal static class UnpublishPost
{
    public sealed record Command(
        Id<Account> AccountId,
        Id<Post> PostId
    ) : IRequest<ErrorOr<Nothing>>;

    public sealed class Endpoint :
        IEndpoint<PostsEndpointConfiguration>
    {
        public IEndpointConventionBuilder MapEndpoint(
            IEndpointRouteBuilder builder) => builder
                .MapDelete(
                    "{id:guid}/publish",
                    async (
                        Guid id,
                        ClaimsPrincipal principal,
                        ISender sender,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await sender.Send(
                            new Command(
                                Id<Account>.From(principal.Sub),
                                Id<Post>.From(id)),
                            cancellationToken);

                        return result.Match(
                            _ => Results.NoContent(),
                            ErrorResults.Problem);
                    })
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .RequireAuthorization()
                .WithName("UnpublishPost");
    }

    public sealed class Handler(
        ProstDbContext context,
        IFusionCache cache
    ) : IRequestHandler<Command, ErrorOr<Nothing>>
    {
        public async ValueTask<ErrorOr<Nothing>> Handle(
            Command command,
            CancellationToken cancellationToken)
        {
            await context.PublishedPosts
                .Where(p =>
                    p.PostId == command.PostId &&
                    p.AccountId == command.AccountId)
                .ExecuteDeleteAsync(cancellationToken);

            await cache.RemoveByTagAsync(
                $"published-post:{command.PostId}",
                token: cancellationToken);

            await cache.RemoveByTagAsync(
                "published-posts:pages",
                token: cancellationToken);

            return Error.Nothing;
        }
    }
}
