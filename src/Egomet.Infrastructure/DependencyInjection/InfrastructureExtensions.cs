
using System;
using Egomet.Application.Abstractions;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Core.Repositories;
using Egomet.Infrastructure.CrossCutting;
using Egomet.Infrastructure.Exceptions;
using Egomet.Infrastructure.Messaging.Outbox;
using Egomet.Infrastructure.Repositories;
using Egomet.Infrastructure.Security;
using Egomet.Infrastructure.Security.Authentication;
using Egomet.Infrastructure.Settings;
using Egomet.Infrastructure.UnitOfWork;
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
        services.AddJwtAuthentication(configuration);

        var sessionSettings = configuration
            .GetSection(nameof(SessionSettings))
            .Get<SessionSettings>()
            ?? throw new InfrastructureException(
                $"Missing or invalid configuration section '{nameof(SessionSettings)}'.");

        if (sessionSettings.MaxSessionsPerUser <= 0 ||
            sessionSettings.RefreshTokenExpirationDays <= 0)
            throw new InfrastructureException(
                "Session limits and refresh token lifetime must be positive.");

        services.AddSingleton(sessionSettings);
        services.AddSingleton<IAuthTokenPolicy, AuthTokenPolicy>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.AddSingleton<IRefreshTokenService, Sha256RefreshTokenService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IEventOutbox, PostgresEventOutbox>();
        services.AddScoped<ISessionService, PostgresSessionService>();
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        return services;
    }
}