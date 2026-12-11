
using System;
using Serilog;
using Serilog.Events;

namespace Egomet.Api.Logging;

/// <summary>
/// Provides Serilog logging configuration for the API host,
/// including log levels, contextual enrichment
/// and hourly rolling file output.
/// </summary>
public static class SerilogLogging
{
    public static IHostBuilder AddSerilogLogging(
        this IHostBuilder host)
    {
        host.UseSerilog((context, config) =>
        {
            var filename = context.Configuration
                .GetValue<string>("Logging:SerilogSettings:Filename");

            if (string.IsNullOrWhiteSpace(filename))
                throw new InvalidOperationException(
                    "Logging:SerilogSettings:Filename is missing or empty.");

            var logDirectory = Path.Combine(
                context.HostingEnvironment.ContentRootPath,
                "Logs");

            Directory.CreateDirectory(logDirectory);

            config
                .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                .MinimumLevel.Override("System", LogEventLevel.Error)
                .MinimumLevel.Verbose()
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: Path.Combine(logDirectory, filename),
                    rollingInterval: RollingInterval.Hour,
                    outputTemplate:
                        "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] " +
                        "{SourceContext} {CorrelationId} {Message:lj} {NewLine}{Exception}"
                );
        });

        return host;
    }
}
