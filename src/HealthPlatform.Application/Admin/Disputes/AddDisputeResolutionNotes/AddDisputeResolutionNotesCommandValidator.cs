using FluentValidation;
using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes.AddDisputeResolutionNotes;

public sealed class AddDisputeResolutionNotesCommandValidator : AbstractValidator<AddDisputeResolutionNotesCommand>
{
    public AddDisputeResolutionNotesCommandValidator()
    {
        RuleFor(x => x.DisputeId).NotEmpty();
        RuleFor(x => x.Notes)
            .NotEmpty()
            .MaximumLength(Dispute.MaxResolutionNotesLength);
    }
}
