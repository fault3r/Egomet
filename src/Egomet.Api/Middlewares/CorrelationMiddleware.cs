using Egomet.Application.Abstractions;

namespace Egomet.Api.Middlewares;

public sealed class CorrelationMiddleware(
    RequestDelegate next,
    ILogger<CorrelationMiddleware> logger)
{
    private const string HeaderName = "X-Correlation-ID";

    public async Task InvokeAsync(
        HttpContext context,
        ICorrelationContext correlationContext)
    {
        var suppliedId = context.Request.Headers[HeaderName].FirstOrDefault();
        var correlationId = Guid.TryParse(suppliedId, out var parsedId)
            ? parsedId.ToString("D")
            : Guid.NewGuid().ToString("D");

        correlationContext.Set(correlationId);
        context.Response.Headers[HeaderName] = correlationId;

        using (logger.BeginScope(
            new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            }))
        {
            try
            {
                await next(context);
            }
            finally
            {
                correlationContext.Reset();
            }
        }
    }
}
