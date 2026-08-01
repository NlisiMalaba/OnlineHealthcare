using FluentValidation;
using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes.CloseDispute;

public sealed class CloseDisputeCommandValidator : AbstractValidator<CloseDisputeCommand>
{
    public CloseDisputeCommandValidator()
    {
        RuleFor(x => x.DisputeId).NotEmpty();
        RuleFor(x => x.ClosedByAdminUserId).NotEmpty();
        RuleFor(x => x.ClosingNotes)
            .MaximumLength(Dispute.MaxResolutionNotesLength)
            .When(x => x.ClosingNotes is not null);
    }
}
