using Application.Abstractions;
using StackExchange.Redis;

namespace Infrastructure.RateLimiting;

public sealed class RedisSlidingWindowRateLimitService(IConnectionMultiplexer redis) : IRateLimitService
{
    public async Task<RateLimitDecision> EvaluateAsync(Guid tenantId, Guid? userId, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        const int windowSeconds = 60;
        const int tenantLimit = 120;
        const int userLimit = 30;

        var tenantAllowed = await EvaluateScopeAsync(db, $"ratelimit:tenant:{tenantId}", now, windowSeconds, tenantLimit);
        if (!tenantAllowed)
            return new RateLimitDecision(false, windowSeconds, "tenant");

        if (userId is null)
            return new RateLimitDecision(true, 0, "tenant");

        var userAllowed = await EvaluateScopeAsync(db, $"ratelimit:user:{tenantId}:{userId}", now, windowSeconds, userLimit);
        return userAllowed
            ? new RateLimitDecision(true, 0, "user")
            : new RateLimitDecision(false, windowSeconds, "user");
    }

    private static async Task<bool> EvaluateScopeAsync(IDatabase db, RedisKey key, long now, int windowSeconds, int limit)
    {
        var tran = db.CreateTransaction();

        _ = tran.SortedSetRemoveRangeByScoreAsync(key, double.NegativeInfinity, now - windowSeconds);

        _ = tran.SortedSetAddAsync(key, Guid.NewGuid().ToString("N"), now);

        var countTask = tran.SortedSetLengthAsync(key);

        _ = tran.KeyExpireAsync(key, TimeSpan.FromSeconds(windowSeconds));

        await tran.ExecuteAsync();

        return await countTask <= limit;
    }
}
