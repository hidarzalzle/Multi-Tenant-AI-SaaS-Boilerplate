using Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Tenancy;

public sealed class HeaderOrSubdomainTenantResolver(ITenantRepository tenantRepository) : ITenantResolver
{
    public async Task<TenantResolutionResult> ResolveAsync(HttpContext httpContext, CancellationToken cancellationToken = default)
    {
        if (httpContext.Request.Headers.TryGetValue("X-Tenant-ID", out var headerValue)
            && Guid.TryParse(headerValue, out var tenantId))
        {
            var tenant = await tenantRepository.GetByIdAsync(tenantId, cancellationToken)
                ?? throw new InvalidOperationException("Tenant not found.");

            return new TenantResolutionResult(tenant.Id, tenant.Slug, "header");
        }

        var host = httpContext.Request.Host.Host;
        var segments = host.Split('.');

        if (segments.Length < 3)
            throw new InvalidOperationException("Subdomain tenant resolution requires format <tenant>.domain.tld");

        var slug = segments[0];
        var bySlug = await tenantRepository.GetBySlugAsync(slug, cancellationToken)
            ?? throw new InvalidOperationException("Tenant not found.");

        return new TenantResolutionResult(bySlug.Id, bySlug.Slug, "subdomain");
    }
}
