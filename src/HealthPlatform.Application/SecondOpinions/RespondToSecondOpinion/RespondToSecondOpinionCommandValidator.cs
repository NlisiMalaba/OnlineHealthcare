using FluentValidation;
using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;

public sealed class RespondToSecondOpinionCommandValidator : AbstractValidator<RespondToSecondOpinionCommand>
{
    public RespondToSecondOpinionCommandValidator()
    {
        RuleFor(x => x.SecondOpinionId)
            .NotEmpty();

        RuleFor(x => x.Action)
            .IsInEnum();

        RuleFor(x => x.ClinicalNotes)
            .NotEmpty()
            .MaximumLength(4000)
            .When(x => x.Action == SecondOpinionResponseAction.Accept);

        RuleFor(x => x.DeclineReason)
            .NotEmpty()
            .MaximumLength(1000)
            .When(x => x.Action == SecondOpinionResponseAction.Decline);
    }
}
