namespace Application.Abstractions;

public interface ITenantContextAccessor
{
    Guid TenantId { get; }
    Guid? UserId { get; }
    string? TenantSlug { get; }
}
