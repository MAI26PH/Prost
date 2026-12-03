namespace Prost.Api.Data.Diagnostics;

internal static class DatabaseHealthCheckExtensions
{
    public static IHealthChecksBuilder AddDatabaseHealthCheck(
        this IHealthChecksBuilder builder,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException(
                "Connection string 'Database' is not configured.");

        return builder.AddNpgSql(
            connectionString,
            name: "database",
            tags: ["ready"]);
    }
}
