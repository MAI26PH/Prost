using Microsoft.EntityFrameworkCore;

namespace Prost.Api.Data;

internal static class ProstDbContextDependencyInjectionExtensions
{
    public static IServiceCollection AddProstDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException(
                "Connection string 'Database' is not configured.");

        return services.AddDbContext<ProstDbContext>(options =>
            options.UseNpgsql(connectionString));
    }
}
