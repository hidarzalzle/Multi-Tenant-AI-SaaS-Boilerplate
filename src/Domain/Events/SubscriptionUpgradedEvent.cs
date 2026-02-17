using Domain.Common;
using Domain.Enums;

namespace Domain.Events;

public sealed record SubscriptionUpgradedEvent(Guid TenantId, SubscriptionTier NewTier) : IDomainEvent
{
    public DateTime OccurredAtUtc { get; } = DateTime.UtcNow;
}
