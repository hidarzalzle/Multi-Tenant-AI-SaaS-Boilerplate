namespace Application.Abstractions;

public interface IAIProvider
{
    Task<AIProviderResponse> GenerateAsync(AIProviderRequest request, CancellationToken cancellationToken = default);
}

public sealed record AIProviderRequest(Guid TenantId, string Prompt, string ModelName, decimal Temperature, int MaxTokens);
public sealed record AIProviderResponse(string Output, int PromptTokens, int CompletionTokens, decimal SimulatedCost);
