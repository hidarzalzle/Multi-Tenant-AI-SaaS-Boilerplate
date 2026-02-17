using Application.Abstractions;
using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.AI;

public sealed record GenerateAiResponseCommand(AIRequestDto Request) : IRequest<AIResponseDto>;

public sealed class GenerateAiResponseCommandHandler(
    ITenantRepository tenantRepository,
    IUsageRepository usageRepository,
    ITenantContextAccessor tenantContextAccessor,
    IAIProvider aiProvider,
    IWebhookDispatcher webhookDispatcher) : IRequestHandler<GenerateAiResponseCommand, AIResponseDto>
{
    public async Task<AIResponseDto> Handle(GenerateAiResponseCommand command, CancellationToken cancellationToken)
    {
        var tenant = await tenantRepository.GetByIdAsync(tenantContextAccessor.TenantId, cancellationToken)
            ?? throw new InvalidOperationException("Tenant context is invalid.");

        var modelName = command.Request.Model ?? tenant.ModelConfiguration.ModelName;
        var temperature = command.Request.Temperature ?? tenant.ModelConfiguration.Temperature;
        var maxTokens = command.Request.MaxTokens ?? tenant.ModelConfiguration.MaxTokens;

        var providerResponse = await aiProvider.GenerateAsync(
            new AIProviderRequest(tenant.Id, command.Request.Prompt, modelName, temperature, maxTokens),
            cancellationToken);

        var totalTokens = providerResponse.PromptTokens + providerResponse.CompletionTokens;
        tenant.RecordUsage(totalTokens);

        await usageRepository.AddAsync(new UsageRecord(
            tenant.Id,
            tenantContextAccessor.UserId,
            "ai.generate",
            totalTokens,
            providerResponse.SimulatedCost), cancellationToken);

        await tenantRepository.SaveAsync(tenant, cancellationToken);

        await webhookDispatcher.QueueAsync(tenant.Id, "ai.request.completed", new
        {
            TenantId = tenant.Id,
            Tokens = totalTokens,
            providerResponse.SimulatedCost
        }, cancellationToken);

        return new AIResponseDto(
            providerResponse.Output,
            providerResponse.PromptTokens,
            providerResponse.CompletionTokens,
            totalTokens,
            providerResponse.SimulatedCost);
    }
}
