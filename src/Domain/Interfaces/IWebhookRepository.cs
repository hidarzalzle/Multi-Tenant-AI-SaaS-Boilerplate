using Domain.Entities;

namespace Domain.Interfaces;

public interface IWebhookRepository
{
    Task<IReadOnlyCollection<WebhookSubscription>> GetActiveByTenantAsync(Guid tenantId, string eventType, CancellationToken cancellationToken = default);
    Task EnqueueAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<WebhookEvent>> DequeuePendingAsync(int batchSize, CancellationToken cancellationToken = default);
    Task SaveAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default);
}
