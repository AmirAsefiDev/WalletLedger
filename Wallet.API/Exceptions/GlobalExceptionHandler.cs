using BuildingBlocks;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Wallet.API.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail, errors) = exception switch
        {
            ValidationException vex => (StatusCodes.Status400BadRequest,
                    "Validation Failed",
                    vex.Errors.Any() ? "One or more validation errors occurred." : vex.Message,
                    vex.Errors.Any()
                        ? vex.Errors.GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key,
                                g => g.Select(e => e.ErrorMessage).ToArray())
                        : null
                ),
            DomainException dex => (
                StatusCodes.Status422UnprocessableEntity,
                "Domain rule violation",
                dex.Message,
                (IDictionary<string, string[]>?)null
            ),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You do not have permission to perform this action.",
                    null
                ),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
                    "Concurrency conflict",
                    "The resource was modified concurrently. Please retry.",
                    null
                ),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found", exception.Message, null),
            Polly.CircuitBreaker.BrokenCircuitException => (StatusCodes.Status503ServiceUnavailable,
                "Service unavailable", "Payment service temporarily unavailable", null),
            Polly.Timeout.TimeoutRejectedException => (StatusCodes.Status504GatewayTimeout, "Gateway timeout",
                "Payment service timed out",
                null),
            HttpRequestException => (StatusCodes.Status502BadGateway, "Bad gateway",
                "Could not reach payment service",
                null),
            _ => (StatusCodes.Status500InternalServerError,
                "InternalServerError",
                "An unexpected error occurred.",
                null)
        };

        if (statusCode >= 500)
            _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", httpContext.TraceIdentifier);
        else
            _logger.LogWarning(exception, "Request failed with {StatusCode}. TraceId: {TraceId}", statusCode,
                httpContext.TraceIdentifier);
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;
        if (errors != null)
            problem.Extensions["errors"] = errors;
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}