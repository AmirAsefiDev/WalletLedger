namespace WalletLedger.Gateway.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
{
    public const string HeaderName = "X-Correlation-Id";

    /// <summary>
    /// (Allows GUIDs and test-123. Blocks spaces, newlines, commas, and log-injection junk.)
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private static bool IsSafe(string value)
    {
        return value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[HeaderName].ToString();
        var correlationId = string.IsNullOrWhiteSpace(incoming) || incoming.Length > 64 || !IsSafe(incoming)
            ? Guid.NewGuid().ToString("N")
            : incoming;
        context.Request.Headers[HeaderName] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });
        using (logger.BeginScope("CorrelationId:{CorrelationId}", correlationId))
        {
            await next(context);
            logger.LogInformation("Proxied {Method} {Path} -> {StatusCode}", context.Request.Method,
                context.Request.Path, context.Response.StatusCode);
        }
    }
}