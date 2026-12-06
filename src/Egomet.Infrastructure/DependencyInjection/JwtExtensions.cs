
using System;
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
        var settings = configuration
            .GetSection(nameof(JwtSettings))
            .Get<JwtSettings>()
            ?? throw new InfrastructureException(
                $"Missing or invalid configuration section '{nameof(JwtSettings)}'."
            );

        var tokenValidator = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(settings.SigningKey)
            ),
        };

        services.AddAuthentication(config =>
        {
            config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(config =>
            {
                config.TokenValidationParameters = validator;
                config.SaveToken = true;
                config.RequireHttpsMetadata = false;
            });
            
        services.AddSingleton<ITokenService>(_ =>
            new JwtTokenService(settings));

        return services;
    }

        
    }
}
