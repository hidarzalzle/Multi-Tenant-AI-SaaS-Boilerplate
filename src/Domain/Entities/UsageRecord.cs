using Domain.Common;

namespace Domain.Entities;

public sealed class UsageRecord : Entity
{
    private UsageRecord() { }

    public UsageRecord(Guid tenantId, Guid? userId, string operation, int tokens, decimal simulatedCost)
    {
        TenantId = tenantId;
        UserId = userId;
        Operation = operation;
        Tokens = tokens;
        SimulatedCost = simulatedCost;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid TenantId { get; private set; }
    public Guid? UserId { get; private set; }
    public string Operation { get; private set; } = string.Empty;
    public int Tokens { get; private set; }
    public decimal SimulatedCost { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
}
