namespace Application.DTOs;

public sealed record AIRequestDto(string Prompt, string? Model = null, decimal? Temperature = null, int? MaxTokens = null);
