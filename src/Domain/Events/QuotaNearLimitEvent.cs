using Domain.Common;

namespace Domain.Events;

public sealed record QuotaNearLimitEvent(Guid TenantId, int CurrentUsage, int Limit) : IDomainEvent
{
    public DateTime OccurredAtUtc { get; } = DateTime.UtcNow;
}
