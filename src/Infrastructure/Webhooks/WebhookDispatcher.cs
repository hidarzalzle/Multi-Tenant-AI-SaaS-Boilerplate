using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Application.Abstractions;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Webhooks;

public sealed class WebhookDispatcher(IWebhookRepository webhookRepository) : IWebhookDispatcher
{
    public async Task QueueAsync(Guid tenantId, string eventType, object payload, CancellationToken cancellationToken = default)
    {
        var evt = new WebhookEvent(tenantId, eventType, JsonSerializer.Serialize(payload));
        await webhookRepository.EnqueueAsync(evt, cancellationToken);
    }

    public static string ComputeHmac(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
