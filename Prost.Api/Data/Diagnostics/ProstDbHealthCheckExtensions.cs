namespace Prost.Api.Data.Diagnostics;

internal static class ProstDbHealthCheckExtensions
{
    public static IHealthChecksBuilder AddProstDbHealthCheck(
        this IHealthChecksBuilder builder,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException(
                "Connection string 'Database' is not configured.");

        return builder.AddNpgSql(
            connectionString,
            name: "prostdb",
            tags: ["ready"]);
    }
}
