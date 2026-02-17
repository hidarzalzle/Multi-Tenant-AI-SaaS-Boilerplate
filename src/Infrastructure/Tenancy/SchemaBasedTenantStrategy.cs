namespace Infrastructure.Tenancy;

public sealed class SchemaBasedTenantStrategy : ITenantStrategy
{
    public string Name => "schema";

    public string BuildIsolationKey(Guid tenantId)
    {
        // Stub for future implementation where each tenant has dedicated DB schema.
        return $"tenant_{tenantId:N}";
    }
}
