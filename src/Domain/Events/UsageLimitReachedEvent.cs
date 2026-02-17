using Domain.Common;

namespace Domain.Events;

public sealed record UsageLimitReachedEvent(Guid TenantId, int CurrentUsage) : IDomainEvent
{
    public DateTime OccurredAtUtc { get; } = DateTime.UtcNow;
}
