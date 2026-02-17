namespace Infrastructure.Tenancy;

public sealed class RowBasedTenantStrategy : ITenantStrategy
{
    public string Name => "row";
    public string BuildIsolationKey(Guid tenantId) => tenantId.ToString("N");
}
