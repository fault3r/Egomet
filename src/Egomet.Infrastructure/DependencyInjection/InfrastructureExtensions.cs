
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Egomet.Infrastructure.DependencyInjection;

/// <summary>
/// Provides extension methods for registering infrastructure services
/// and dependencies in the dependency injection container.
/// </summary>
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddEfPostgresDbContext(configuration);

        return services;
    }
}