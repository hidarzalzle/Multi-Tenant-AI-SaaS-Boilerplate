using Domain.Common;

namespace Domain.Entities;

public sealed class WebhookEvent : Entity
{
    private WebhookEvent() { }

    public WebhookEvent(Guid tenantId, string eventType, string payload)
    {
        TenantId = tenantId;
        EventType = eventType;
        Payload = payload;
        Status = "Pending";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid TenantId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public int AttemptCount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? LastAttemptAtUtc { get; private set; }

    public void MarkSucceeded()
    {
        Status = "Succeeded";
        LastAttemptAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed()
    {
        AttemptCount += 1;
        LastAttemptAtUtc = DateTime.UtcNow;
        Status = AttemptCount >= 5 ? "DeadLetter" : "Pending";
    }
}
