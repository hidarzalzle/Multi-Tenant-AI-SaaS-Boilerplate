using Microsoft.AspNetCore.Http;

namespace Infrastructure.Tenancy;

public interface ITenantResolver
{
    Task<TenantResolutionResult> ResolveAsync(HttpContext httpContext, CancellationToken cancellationToken = default);
}

public sealed record TenantResolutionResult(Guid TenantId, string TenantSlug, string Strategy);
