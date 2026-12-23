using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.Exceptions;
using ResolveAI.Domain.Exceptions;
using ResolveAI.API.Middleware;

namespace ResolveAI.API.ExceptionHandlers;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            AuthenticationException =>
                (StatusCodes.Status401Unauthorized,
                 "Authentication failed"),

            UnauthorizedAccessException =>
                (StatusCodes.Status401Unauthorized,
                 "Unauthorized"),

            ForbiddenException =>
                (StatusCodes.Status403Forbidden,
                 "Access denied"),

            NotFoundException =>
                (StatusCodes.Status404NotFound,
                 "Resource not found"),

            ConflictException =>
                (StatusCodes.Status409Conflict,
                 "Resource conflict"),

            DomainException =>
                (StatusCodes.Status409Conflict,
                 "Business rule violation"),

            ArgumentException =>
                (StatusCodes.Status400BadRequest,
                 "Invalid request"),

                AIProviderException => (
    StatusCodes.Status503ServiceUnavailable,
    "AI service unavailable"
),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "Internal server error")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with {ExceptionType}. " +
                "StatusCode: {StatusCode}, TraceId: {TraceId}",
                exception.GetType().Name,
                statusCode,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,

            Title = title,

            Detail = statusCode >= 500
                ? "An unexpected error occurred."
                : exception.Message,

            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        problemDetails.Extensions["correlationId"] =
    httpContext.Items[
        CorrelationIdMiddleware.ItemKey]?.ToString()
    ?? httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}