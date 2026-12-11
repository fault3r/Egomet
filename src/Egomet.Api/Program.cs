
using System;
using Egomet.Api.Logging;
using Egomet.Infrastructure.Settings;
using Egomet.Infrastructure.DependencyInjection;
using Egomet.Infrastructure.Exceptions;

/// <summary>
/// Configures and starts the Egomet API application,
/// </summary>

var builder = WebApplication.CreateBuilder(args);

var settings = builder.Configuration
    .GetSection(nameof(AppSettings))
    .Get<AppSettings>()
        ?? throw new InfrastructureException(
            $"Missing or invalid configuration section '{nameof(AppSettings)}'.");

builder.Host.AddSerilogLogging();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapGet(
    "/",
    () => $"Service Name: {settings.Name}\n" +
        $"Version: {settings.Version}"
);

app.Logger.LogInformation("service started.");

app.Run();
