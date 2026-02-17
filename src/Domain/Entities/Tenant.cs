using Domain.Common;
using Domain.Enums;
using Domain.Events;
using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class Tenant : AggregateRoot
{
    private readonly List<string> _allowedModels = [];

    private Tenant() { }

    public Tenant(string slug, string name, SubscriptionTier tier)
    {
        Slug = slug;
        Name = name;
        Tier = tier;
        ModelConfiguration = ModelConfiguration.Default();
        ApplyTierDefaults(tier);
    }

    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public SubscriptionTier Tier { get; private set; }
    public ModelConfiguration ModelConfiguration { get; private set; } = ModelConfiguration.Default();
    public int MonthlyTokensConsumed { get; private set; }
    public int MonthlyRequestsConsumed { get; private set; }
    public IReadOnlyCollection<string> AllowedModels => _allowedModels.AsReadOnly();

    public void ConfigureModel(ModelConfiguration configuration)
    {
        if (!_allowedModels.Contains(configuration.ModelName))
            throw new InvalidOperationException($"Model '{configuration.ModelName}' is not allowed for {Tier}");

        ModelConfiguration = configuration;
    }

    public void RecordUsage(int tokens)
    {
        MonthlyTokensConsumed += tokens;
        MonthlyRequestsConsumed += 1;

        if (MonthlyTokensConsumed >= (int)(ModelConfiguration.MonthlyTokenLimit * 0.9m))
            RaiseDomainEvent(new QuotaNearLimitEvent(Id, MonthlyTokensConsumed, ModelConfiguration.MonthlyTokenLimit));

        if (MonthlyTokensConsumed >= ModelConfiguration.MonthlyTokenLimit)
            RaiseDomainEvent(new UsageLimitReachedEvent(Id, MonthlyTokensConsumed));
    }

    public void UpgradeTier(SubscriptionTier newTier)
    {
        Tier = newTier;
        ApplyTierDefaults(newTier);
        RaiseDomainEvent(new SubscriptionUpgradedEvent(Id, newTier));
    }

    private void ApplyTierDefaults(SubscriptionTier tier)
    {
        _allowedModels.Clear();

        switch (tier)
        {
            case SubscriptionTier.Free:
                _allowedModels.Add("gpt-4o-mini");
                ModelConfiguration = new ModelConfiguration("gpt-4o-mini", 0.3m, 1000, 250_000);
                break;
            case SubscriptionTier.Pro:
                _allowedModels.AddRange(["gpt-4o-mini", "gpt-4.1-mini", "gpt-4.1"]);
                ModelConfiguration = new ModelConfiguration("gpt-4.1-mini", 0.5m, 2000, 2_000_000);
                break;
            case SubscriptionTier.Enterprise:
                _allowedModels.AddRange(["gpt-4o-mini", "gpt-4.1-mini", "gpt-4.1", "o4-mini"]);
                ModelConfiguration = new ModelConfiguration("gpt-4.1", 0.6m, 4000, 20_000_000);
                break;
        }
    }
}
