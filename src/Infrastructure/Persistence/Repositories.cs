using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class TenantRepository(AppDbContext dbContext) : ITenantRepository
{
    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Tenants.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        dbContext.Tenants.FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);

    public async Task SaveAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        dbContext.Update(tenant);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UsageRepository(AppDbContext dbContext) : IUsageRepository
{
    public async Task AddAsync(UsageRecord usageRecord, CancellationToken cancellationToken = default)
    {
        await dbContext.UsageRecords.AddAsync(usageRecord, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class WebhookRepository(AppDbContext dbContext) : IWebhookRepository
{
    public async Task<IReadOnlyCollection<WebhookSubscription>> GetActiveByTenantAsync(Guid tenantId, string eventType, CancellationToken cancellationToken = default)
    {
        var hooks = await dbContext.WebhookSubscriptions
            .Where(x => x.TenantId == tenantId && x.IsEnabled)
            .ToListAsync(cancellationToken);

        return hooks;
    }

    public async Task EnqueueAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default)
    {
        await dbContext.WebhookEvents.AddAsync(webhookEvent, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<WebhookEvent>> DequeuePendingAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        return await dbContext.WebhookEvents
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default)
    {
        dbContext.WebhookEvents.Update(webhookEvent);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
