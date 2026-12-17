
using System;
using Egomet.Infrastructure.Exceptions;
using Egomet.Infrastructure.Persistence.Contexts;
using Egomet.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Egomet.Infrastructure.DependencyInjection;

/// <summary>
/// Provides extension methods for configuring and registering
/// the PostgreSQL Entity Framework Core database context,
/// including connection settings and transient-failure retries.
/// </summary>
public static class PostgresDbContextExtensions
{
    public static IServiceCollection AddEfPostgresDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(nameof(PostgresSettings))
            .Get<PostgresSettings>()
            ?? throw new InfrastructureException(
                $"Missing or invalid configuration section '{nameof(PostgresSettings)}'.");

        if (string.IsNullOrWhiteSpace(settings.Host) ||
            settings.Port is <= 0 or > 65535 ||
            string.IsNullOrWhiteSpace(settings.Username) ||
            string.IsNullOrWhiteSpace(settings.Password) ||
            string.IsNullOrWhiteSpace(settings.Database))
            throw new InfrastructureException(
                "PostgreSQL host, port, username, password and database must be configured.");

        var connectionString = settings.ToConnectionString();

        services.AddDbContext<PostgresDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                config =>
                {
                    config.MigrationsAssembly(
                        typeof(PostgresDbContext).Assembly.FullName);

                    config.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null
                    );
                });
        });

        services.AddScoped<IDatabaseContext>(
            provider => provider.GetRequiredService<PostgresDbContext>());

        return services;
    }
}
