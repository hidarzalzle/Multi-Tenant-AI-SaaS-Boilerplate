namespace Application.Abstractions;

public interface IRateLimitService
{
    Task<RateLimitDecision> EvaluateAsync(Guid tenantId, Guid? userId, CancellationToken cancellationToken = default);
}

public sealed record RateLimitDecision(bool IsAllowed, int RetryAfterSeconds, string Scope);
