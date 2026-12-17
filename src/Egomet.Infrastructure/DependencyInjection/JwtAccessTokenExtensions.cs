
using System;
using System.Security.Claims;
using System.Text;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Infrastructure.Exceptions;
using Egomet.Infrastructure.Security.Authentication;
using Egomet.Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Egomet.Infrastructure.DependencyInjection;

/// <summary>
/// Provides extension methods for configuring JWT bearer authentication
/// and registering the token service with the dependency injection container.
/// </summary>
public static class JwtAccessTokenExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(nameof(JwtSettings))
            .Get<JwtSettings>()
            ?? throw new InfrastructureException(
                $"Missing or invalid configuration section '{nameof(JwtSettings)}'.");

        if (string.IsNullOrWhiteSpace(settings.SigningKey) ||
            Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
            throw new InfrastructureException(
                "JWT signing key must be configured with at least 32 bytes.");

        if (string.IsNullOrWhiteSpace(settings.Issuer) ||
            string.IsNullOrWhiteSpace(settings.Audience) ||
            settings.TokenExpirationMinutes <= 0)
            throw new InfrastructureException(
                "JWT issuer, audience and a positive token lifetime must be configured.");

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SigningKey));

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            ValidateIssuer = true,
            ValidIssuer = settings.Issuer,

            ValidateAudience = true,
            ValidAudience = settings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),

            RoleClaimType = "role",
        };

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = validationParameters;
            options.MapInboundClaims = false;
            options.EventsType = typeof(SessionValidationJwtBearerEvents);
        });

        services.AddSingleton(settings);
        services.AddScoped<SessionValidationJwtBearerEvents>();
        services.AddSingleton<IAccessTokenService>(
            _ => new JwtAccessTokenService(settings));

        return services;
    }
}