using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsageRecordConfiguration : IEntityTypeConfiguration<UsageRecord>
{
    public void Configure(EntityTypeBuilder<UsageRecord> builder)
    {
        builder.ToTable("usage_records");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Operation).HasMaxLength(100).IsRequired();
        builder.Property(x => x.SimulatedCost).HasPrecision(18, 6);
        builder.HasIndex(x => new { x.TenantId, x.CreatedAtUtc });
    }
}
