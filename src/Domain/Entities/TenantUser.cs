using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public sealed class TenantUser : Entity
{
    private TenantUser() { }

    public TenantUser(Guid tenantId, Guid userId, TenantRole role)
    {
        TenantId = tenantId;
        UserId = userId;
        Role = role;
    }

    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public TenantRole Role { get; private set; }
}
