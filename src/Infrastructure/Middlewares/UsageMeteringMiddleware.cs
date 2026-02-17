using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Middlewares;

public sealed class UsageMeteringMiddleware(RequestDelegate next, ILogger<UsageMeteringMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/ai"))
        {
            await next(context);
            return;
        }

        var startedAt = DateTime.UtcNow;
        await next(context);
        var latencyMs = (DateTime.UtcNow - startedAt).TotalMilliseconds;

        logger.LogInformation("AI request metered path={Path} status={StatusCode} latencyMs={Latency}",
            context.Request.Path, context.Response.StatusCode, latencyMs);
    }
}
