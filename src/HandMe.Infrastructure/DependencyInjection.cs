using HandMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HandMe.Infrastructure;

public static class DependencyInjection
{
    public const string DatabaseConnectionName = "Database";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{DatabaseConnectionName}' is not configured. " +
                "Configure it via appsettings.Development.json, user-secrets, or environment variables.");
        }

        services.AddDbContext<HandMeDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(HandMeDbContext).Assembly.FullName)));

        return services;
    }
}
