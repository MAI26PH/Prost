using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Prost.Api.Data.Seeding;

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

        return services.AddDbContext<ProstDbContext>((sp, options) => options
            .UseNpgsql(connectionString)
            .AddInterceptors(sp.GetServices<IInterceptor>())
            .UseSeeding((context, performed) =>
            {
                var seeders = sp.GetServices<ISeeder>();

                foreach (var seeder in seeders)
                {
                    if (seeder.Seed(context))
                    {
                        context.SaveChanges();
                    }
                }
            })
            .UseAsyncSeeding(async (context, performed, ct) =>
            {
                var seeders = sp.GetServices<ISeeder>();

                foreach (var seeder in seeders)
                {
                    if (await seeder.SeedAsync(context, ct))
                    {
                        await context.SaveChangesAsync(ct);
                    }
                }
            }));
    }
}
