using Application.Abstractions;

namespace Infrastructure.AI;

public sealed class SimulatedOpenAiProvider : IAIProvider
{
    public Task<AIProviderResponse> GenerateAsync(AIProviderRequest request, CancellationToken cancellationToken = default)
    {
        var promptTokens = Math.Max(10, request.Prompt.Length / 4);
        var completionTokens = Math.Min(request.MaxTokens, Math.Max(64, request.Prompt.Length / 3));
        var cost = ((promptTokens * 0.0000015m) + (completionTokens * 0.000002m));

        return Task.FromResult(new AIProviderResponse(
            $"[Model:{request.ModelName}] Processed prompt: {request.Prompt[..Math.Min(64, request.Prompt.Length)]}",
            promptTokens,
            completionTokens,
            cost));
    }
}
