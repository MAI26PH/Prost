using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Prost.Api.Common.Diagnostics;

internal static class SelfHealthCheckExtensions
{
    public static IHealthChecksBuilder AddSelfHealthCheck(
        this IHealthChecksBuilder builder) =>
        builder.AddCheck(
            name: "self",
            () => HealthCheckResult.Healthy(),
            tags: ["live"]);
}
