using FluentValidation;

namespace HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;

public sealed class RequestSecondOpinionCommandValidator : AbstractValidator<RequestSecondOpinionCommand>
{
    public RequestSecondOpinionCommandValidator()
    {
        RuleFor(x => x.ConsultingDoctorId)
            .NotEmpty();

        RuleFor(x => x.SharedSections)
            .NotNull()
            .Must(sections => sections.Count > 0)
            .WithMessage("At least one health record section must be shared.");

        RuleForEach(x => x.SharedSections)
            .NotEmpty()
            .MaximumLength(100);
    }
}
