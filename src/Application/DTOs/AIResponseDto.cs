namespace Application.DTOs;

public sealed record AIResponseDto(string Output, int PromptTokens, int CompletionTokens, int TotalTokens, decimal SimulatedCost);
