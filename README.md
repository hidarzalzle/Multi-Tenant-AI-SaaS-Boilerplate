# Multi-Tenant AI SaaS Boilerplate (.NET 8)

Production-oriented AI-first SaaS backend foundation implementing Clean Architecture, DDD, MediatR CQRS, multi-tenancy, usage metering, rate limiting, webhooks, and real-time notifications.

## Why this architecture

- **Clean Architecture** isolates domain and application from infrastructure and transport concerns.
- **DDD tactical patterns** keep tenant + subscription + usage rules inside aggregates.
- **MediatR + CQRS** centralizes use-cases and cross-cutting concerns with pipeline behaviors.
- **Strategy abstraction for tenancy** supports row-based isolation now and schema-based in future.

## Project structure

```text
src/
  Domain/
    Common/                # Entity base types, domain events
    Entities/              # Tenant, UsageRecord, Webhook entities
    Enums/                 # Subscription tiers, tenant roles
    Events/                # Quota/usage/subscription domain events
    Interfaces/            # Repository contracts
    ValueObjects/          # ModelConfiguration
  Application/
    Abstractions/          # IAIProvider, IRateLimitService, ITenantContextAccessor
    AI/                    # Generate AI command + validation
    Behaviors/             # MediatR validation/logging pipelines
    DTOs/                  # Request/response contracts
    DependencyInjection/
  Infrastructure/
    AI/                    # OpenAI-like provider abstraction implementation
    Background/            # Webhook retry processor hosted service
    Middlewares/           # Tenant resolution, rate-limit, metering, exception
    Notifications/         # SignalR tenant hub
    Persistence/           # DbContext, EF configurations, repositories, SQL migration
    RateLimiting/          # Redis sliding window
    Tenancy/               # Resolver + strategy pattern
    Webhooks/              # Queue and HMAC signature generation
  Api/
    Program.cs             # Minimal API composition root
    appsettings.json
```

## Multi-tenancy design

- `ITenantResolver` resolves tenant from:
  - `X-Tenant-ID` header (primary)
  - subdomain fallback (`tenant.domain.tld`)
- `TenantContext` stores request-scoped tenant + user information.
- `ITenantStrategy` enables isolation strategy selection:
  - `RowBasedTenantStrategy` (implemented)
  - `SchemaBasedTenantStrategy` (stub for schema-per-tenant rollout)

## Subscription simulation & quotas

`SubscriptionTier`: `Free`, `Pro`, `Enterprise` with tier-specific defaults:
- Monthly token quota
- Allowed models
- Max token setting defaults

`Tenant` aggregate enforces:
- Allowed model checks
- Usage accumulation
- Domain events when near/over quota

## AI module

- `IAIProvider.GenerateAsync` abstraction for provider plugability.
- `SimulatedOpenAiProvider` demonstrates model-agnostic integration.
- Per-tenant model config fields:
  - `ModelName`
  - `Temperature`
  - `MaxTokens`
  - `MonthlyTokenLimit`

## Usage metering + rate limiting

- **UsageMeteringMiddleware** records AI endpoint performance metadata.
- AI command persists usage records with simulated costs.
- **RedisSlidingWindowRateLimitService** enforces per-tenant and per-user throttles.

## Webhook system

- `WebhookSubscription` + `WebhookEvent` persistence.
- `WebhookDispatcher` queues events and signs payloads via HMAC SHA-256.
- `WebhookBackgroundService` retries failed deliveries (up to dead-letter cutoff).
- Trigger points currently wired for AI completion; easy to extend for usage/plan events.

## RBAC & auth

- JWT Bearer configured in infrastructure.
- Policy-based authorization:
  - `TenantAdmin`
  - `TenantManager`
  - `TenantUser`
- Roles are tenant-scoped and expected from identity provider claims.

## Real-time notifications

SignalR hub endpoint:
- `/hubs/tenant-notifications`

Use cases:
- Quota near limit
- AI completion updates

## Example AI request flow

1. `TenantResolutionMiddleware` resolves tenant and fills `TenantContext`.
2. `RateLimitingMiddleware` evaluates tenant/user budgets in Redis.
3. `POST /api/ai/generate` dispatches `GenerateAiResponseCommand`.
4. Command loads tenant config, calls `IAIProvider`, records usage, persists tenant counters.
5. Webhook event (`ai.request.completed`) enqueued.
6. Background worker dispatches webhooks with HMAC signature.
7. SignalR notifications can be published for completion/quota events.

## Running locally (when .NET SDK is available)

```bash
dotnet restore MultiTenantAiSaas.sln
dotnet build MultiTenantAiSaas.sln
```

Dependencies:
- PostgreSQL 15+
- Redis 7+

## Notes for production hardening

- Add outbox pattern for reliable domain event dispatch.
- Add distributed tracing (OpenTelemetry).
- Add tenant-aware key rotation for webhook secrets.
- Add schema strategy implementation with migration orchestration.
- Add idempotency keys for AI and webhook endpoints.
