using System.Text.Json;
using Egomet.Application.Exceptions;
using Egomet.Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Egomet.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (
            context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            var (status, title, detail) = exception switch
            {
                ValidationException =>
                    (StatusCodes.Status400BadRequest, "Validation failed",
                        "One or more validation errors occurred."),
                DomainException =>
                    (StatusCodes.Status400BadRequest, "Invalid request",
                        "The request violates a domain rule."),
                ArgumentException =>
                    (StatusCodes.Status400BadRequest, "Invalid request",
                        "The request contains invalid values."),
                NotFoundException =>
                    (StatusCodes.Status404NotFound, "Not found",
                        "The requested resource was not found."),
                ConflictException =>
                    (StatusCodes.Status409Conflict, "Conflict",
                        exception.Message),
                UnauthorizedException =>
                    (StatusCodes.Status401Unauthorized, "Unauthorized",
                        exception.Message),
                _ => (StatusCodes.Status500InternalServerError,
                    "Internal server error",
                    "An unexpected error occurred.")
            };

            if (status >= StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled request exception.");
            else
                logger.LogInformation(
                    "Request failed with {StatusCode}: {Title}",
                    status,
                    title);

            var correlationId = context.Response.Headers["X-Correlation-ID"]
                .ToString();
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            if (!string.IsNullOrWhiteSpace(correlationId))
                context.Response.Headers["X-Correlation-ID"] = correlationId;

            if (status == StatusCodes.Status401Unauthorized)
                context.Response.Headers.WWWAuthenticate = "Bearer";

            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(failure => failure.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(failure => failure.ErrorMessage)
                            .Distinct()
                            .ToArray());
                var validationDetails = new ValidationProblemDetails(errors)
                {
                    Status = status,
                    Title = title,
                    Instance = context.Request.Path
                };
                AddCorrelationId(context, validationDetails);
                await JsonSerializer.SerializeAsync(
                    context.Response.Body,
                    validationDetails,
                    cancellationToken: context.RequestAborted);
                return;
            }

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };
            AddCorrelationId(context, problem);
            await JsonSerializer.SerializeAsync(
                context.Response.Body,
                problem,
                cancellationToken: context.RequestAborted);
        }
    }

    private static void AddCorrelationId(
        HttpContext context,
        ProblemDetails problem)
    {
        if (context.Response.Headers.TryGetValue(
                "X-Correlation-ID",
                out var correlationId))
            problem.Extensions["correlationId"] = correlationId.ToString();
    }
}
