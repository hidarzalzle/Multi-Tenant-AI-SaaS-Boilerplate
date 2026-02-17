using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        builder.OwnsOne(x => x.ModelConfiguration, model =>
        {
            model.Property(x => x.ModelName).HasColumnName("model_name").HasMaxLength(128);
            model.Property(x => x.Temperature).HasColumnName("temperature").HasPrecision(4, 2);
            model.Property(x => x.MaxTokens).HasColumnName("max_tokens");
            model.Property(x => x.MonthlyTokenLimit).HasColumnName("monthly_token_limit");
        });
        builder.Property<int>("_monthlyRequestsConsumed");
        builder.Property<int>("_monthlyTokensConsumed");
        builder.Property("Tier").HasConversion<string>();
        builder.Ignore(x => x.DomainEvents);
        builder.Navigation(x => x.AllowedModels).Metadata.SetField("_allowedModels");
    }
}
