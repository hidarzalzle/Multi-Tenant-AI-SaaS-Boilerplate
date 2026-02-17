using Application.Abstractions;

namespace Infrastructure.Tenancy;

public sealed class TenantContext : ITenantContextAccessor
{
    public Guid TenantId { get; internal set; }
    public Guid? UserId { get; internal set; }
    public string? TenantSlug { get; internal set; }
    public string? Strategy { get; internal set; }
}
