using Domain.Entities;

namespace Domain.Interfaces;

public interface IUsageRepository
{
    Task AddAsync(UsageRecord usageRecord, CancellationToken cancellationToken = default);
}
