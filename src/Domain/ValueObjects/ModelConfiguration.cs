namespace Domain.ValueObjects;

public sealed record ModelConfiguration(
    string ModelName,
    decimal Temperature,
    int MaxTokens,
    int MonthlyTokenLimit)
{
    public static ModelConfiguration Default() => new("gpt-4o-mini", 0.3m, 1000, 250_000);
}
