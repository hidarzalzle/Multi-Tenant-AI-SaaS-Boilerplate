using Application.Abstractions;
using Infrastructure.Tenancy;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middlewares;

public sealed class RateLimitingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext, IRateLimitService rateLimitService)
    {
        if (!context.Request.Path.StartsWithSegments("/api/ai"))
        {
            await next(context);
            return;
        }

        var decision = await rateLimitService.EvaluateAsync(tenantContext.TenantId, tenantContext.UserId);
        if (decision.IsAllowed)
        {
            await next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.Response.Headers.RetryAfter = decision.RetryAfterSeconds.ToString();
        await context.Response.WriteAsJsonAsync(new
        {
            error = "rate_limit_exceeded",
            scope = decision.Scope,
            retryAfterSeconds = decision.RetryAfterSeconds
        });
    }
}
