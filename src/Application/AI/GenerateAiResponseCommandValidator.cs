using FluentValidation;

namespace Application.AI;

public sealed class GenerateAiResponseCommandValidator : AbstractValidator<GenerateAiResponseCommand>
{
    public GenerateAiResponseCommandValidator()
    {
        RuleFor(x => x.Request.Prompt)
            .NotEmpty()
            .MaximumLength(8_000);

        RuleFor(x => x.Request.MaxTokens)
            .Must(x => x is null || x is > 0 and <= 8_000)
            .WithMessage("MaxTokens must be between 1 and 8000");
    }
}
