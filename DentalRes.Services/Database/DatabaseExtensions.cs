using DentalRes.Model.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DentalRes.Services.Database;

public static class DatabaseExtensions
{
    /// <summary>
    /// Registers the DbContext (scoped). Requires <see cref="DatabaseSettings"/> to be registered.
    /// </summary>
    public static IServiceCollection AddDentalResDatabase(this IServiceCollection services) =>
        services.AddDbContext<DentalResDbContext>((provider, options) =>
            options.UseSqlServer(provider.GetRequiredService<DatabaseSettings>().ConnectionString));

    /// <summary>
    /// Creates the database if it does not exist and applies all pending migrations.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DentalResDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DentalResDbContext>>();
        var databaseName = context.Database.GetDbConnection().Database;

        try
        {
            await context.Database.MigrateAsync();
            logger.LogInformation("Database {Database} is up to date.", databaseName);
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, "Migrating database {Database} failed.", databaseName);
            throw;
        }
    }
}
