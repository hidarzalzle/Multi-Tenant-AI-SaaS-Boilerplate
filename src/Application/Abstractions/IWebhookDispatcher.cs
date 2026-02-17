namespace Application.Abstractions;

public interface IWebhookDispatcher
{
    Task QueueAsync(Guid tenantId, string eventType, object payload, CancellationToken cancellationToken = default);
}
