
using System;
using System.Security.Claims;
using System.Text;
using Egomet.Core.Security.Authentication;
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

            RoleClaimType = ClaimTypes.Role,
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
            options.SaveToken = true;
            options.RequireHttpsMetadata = false;
            options.MapInboundClaims = false;
        });

        services.AddSingleton<IAccessTokenService>(
            _ => new JwtAccessTokenService(
                settings,
                validationParameters.Clone()
            ));

        return services;
    }
}