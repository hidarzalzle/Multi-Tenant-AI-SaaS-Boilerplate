using Infrastructure.Tenancy;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middlewares;

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantResolver resolver, TenantContext tenantContext)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") || context.Request.Path.StartsWithSegments("/health"))
        {
            await next(context);
            return;
        }

        var resolution = await resolver.ResolveAsync(context);
        tenantContext.TenantId = resolution.TenantId;
        tenantContext.TenantSlug = resolution.TenantSlug;
        tenantContext.Strategy = resolution.Strategy;

        if (Guid.TryParse(context.User.FindFirst("sub")?.Value, out var userId))
            tenantContext.UserId = userId;

        await next(context);
    }
}
