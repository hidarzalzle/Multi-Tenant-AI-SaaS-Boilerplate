using Application.Abstractions;
using Domain.Interfaces;
using Infrastructure.AI;
using Infrastructure.Background;
using Infrastructure.Middlewares;
using Infrastructure.Persistence;
using Infrastructure.RateLimiting;
using Infrastructure.Tenancy;
using Infrastructure.Webhooks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Infrastructure.DependencyInjection;

public static class InfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUsageRepository, UsageRepository>();
        services.AddScoped<IWebhookRepository, WebhookRepository>();

        services.AddSingleton<TenantContext>();
        services.AddScoped<ITenantContextAccessor>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantResolver, HeaderOrSubdomainTenantResolver>();
        services.AddSingleton<ITenantStrategy, RowBasedTenantStrategy>();
        services.AddSingleton<ITenantStrategy, SchemaBasedTenantStrategy>();

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));

        services.AddScoped<IRateLimitService, RedisSlidingWindowRateLimitService>();
        services.AddScoped<IAIProvider, SimulatedOpenAiProvider>();
        services.AddScoped<IWebhookDispatcher, WebhookDispatcher>();

        services.AddHostedService<WebhookBackgroundService>();
        services.AddHttpClient("webhooks", client => client.Timeout = TimeSpan.FromSeconds(5));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = configuration["Jwt:Authority"];
                options.Audience = configuration["Jwt:Audience"];
                options.RequireHttpsMetadata = true;
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("TenantAdmin", p => p.RequireRole("Admin"));
            options.AddPolicy("TenantManager", p => p.RequireRole("Admin", "Manager"));
            options.AddPolicy("TenantUser", p => p.RequireRole("Admin", "Manager", "User"));
        });

        return services;
    }

    public static IApplicationBuilder UseInfrastructureMiddlewares(this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseMiddleware<TenantResolutionMiddleware>();
        app.UseMiddleware<RateLimitingMiddleware>();
        app.UseMiddleware<UsageMeteringMiddleware>();
        return app;
    }
}
