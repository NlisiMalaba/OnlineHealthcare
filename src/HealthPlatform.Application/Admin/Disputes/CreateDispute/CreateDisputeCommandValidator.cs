using FluentValidation;
using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes.CreateDispute;

public sealed class CreateDisputeCommandValidator : AbstractValidator<CreateDisputeCommand>
{
    public CreateDisputeCommandValidator()
    {
        RuleFor(x => x.ReporterUserId).NotEmpty();
        RuleFor(x => x.RespondentUserId).NotEmpty();
        RuleFor(x => x.ReporterUserId)
            .NotEqual(x => x.RespondentUserId)
            .WithMessage("Reporter and respondent must be different users.");
        RuleFor(x => x.ReporterPartyType).IsInEnum();
        RuleFor(x => x.RespondentPartyType).IsInEnum();
        RuleFor(x => x.Subject)
            .NotEmpty()
            .MaximumLength(Dispute.MaxSubjectLength);
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(Dispute.MaxDescriptionLength);
    }
}
