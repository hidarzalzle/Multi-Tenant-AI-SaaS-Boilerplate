using Domain.Common;

namespace Domain.Entities;

public sealed class WebhookSubscription : Entity
{
    private readonly List<string> _events = [];

    private WebhookSubscription() { }

    public WebhookSubscription(Guid tenantId, Uri endpoint, string secret, IEnumerable<string> events)
    {
        TenantId = tenantId;
        Endpoint = endpoint;
        Secret = secret;
        _events.AddRange(events);
        IsEnabled = true;
    }

    public Guid TenantId { get; private set; }
    public Uri Endpoint { get; private set; } = new("https://example.com");
    public string Secret { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
    public IReadOnlyCollection<string> Events => _events.AsReadOnly();
}
