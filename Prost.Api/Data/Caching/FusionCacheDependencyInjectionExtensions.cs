using System.Text.Json;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace Prost.Api.Data.Caching;

internal static class FusionCacheDependencyInjectionExtensions
{
    public static IServiceCollection AddFusionCache(
        this IServiceCollection services)
    {
        FusionCacheServiceCollectionExtensions
            .AddFusionCache(services)
            .WithDefaultEntryOptions(new FusionCacheEntryOptions
            {
                Duration = TimeSpan.FromMinutes(15),
                JitterMaxDuration = TimeSpan.FromSeconds(30),
            })
            .WithSerializer(new FusionCacheSystemTextJsonSerializer(
                new JsonSerializerOptions { IncludeFields = true }));

        return services;
    }
}
