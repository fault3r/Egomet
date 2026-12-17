
using System;
using Egomet.Api.Endpoints;
using Egomet.Api.Logging;
using Egomet.Api.Middlewares;
using Egomet.Application.DependencyInjection;
using Egomet.Infrastructure.Settings;
using Egomet.Infrastructure.DependencyInjection;
using Egomet.Infrastructure.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddAuthorization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var settings = builder.Configuration
    .GetSection(nameof(AppSettings))
    .Get<AppSettings>()
        ?? throw new InfrastructureException(
            $"Missing or invalid configuration section '{nameof(AppSettings)}'.");

builder.Host.AddSerilogLogging();

var app = builder.Build();

app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapAdminUserEndpoints();

app.MapGet(
    "/",
    () => $"Service Name: {settings.Name}\n" +
        $"Version: {settings.Version}"
);

app.Logger.LogInformation("service started.");

app.Run();
