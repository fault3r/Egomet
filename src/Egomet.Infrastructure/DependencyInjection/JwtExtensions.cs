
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

public static class JwtExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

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

            RoleClaimType = ClaimTypes.Role,

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        var tokenService = new JwtTokenService(
            settings,
            validationParameters);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = false;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = false;

                options.TokenValidationParameters = validationParameters;
            });

        services.AddSingleton<ITokenService>(tokenService);

        return services;
    }
}