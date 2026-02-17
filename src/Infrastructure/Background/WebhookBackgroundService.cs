using System.Net.Http.Json;
using Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Infrastructure.Webhooks;

namespace Infrastructure.Background;

public sealed class WebhookBackgroundService(
    IServiceProvider serviceProvider,
    IHttpClientFactory httpClientFactory,
    ILogger<WebhookBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceProvider.CreateScope();
            var webhookRepository = scope.ServiceProvider.GetRequiredService<IWebhookRepository>();
            var pending = await webhookRepository.DequeuePendingAsync(50, stoppingToken);

            foreach (var evt in pending)
            {
                try
                {
                    var hooks = await webhookRepository.GetActiveByTenantAsync(evt.TenantId, evt.EventType, stoppingToken);
                    foreach (var hook in hooks)
                    {
                        var client = httpClientFactory.CreateClient("webhooks");
                        var signature = WebhookDispatcher.ComputeHmac(evt.Payload, hook.Secret);
                        using var request = new HttpRequestMessage(HttpMethod.Post, hook.Endpoint)
                        {
                            Content = JsonContent.Create(new { evt.EventType, evt.Payload, evt.CreatedAtUtc })
                        };

                        request.Headers.Add("X-Signature", signature);
                        var response = await client.SendAsync(request, stoppingToken);
                        response.EnsureSuccessStatusCode();
                    }

                    evt.MarkSucceeded();
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Webhook dispatch failed for event {EventId}", evt.Id);
                    evt.MarkFailed();
                }

                await webhookRepository.SaveAsync(evt, stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}
