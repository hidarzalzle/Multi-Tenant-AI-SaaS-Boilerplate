namespace Infrastructure.Tenancy;

public interface ITenantStrategy
{
    string Name { get; }
    string BuildIsolationKey(Guid tenantId);
}
