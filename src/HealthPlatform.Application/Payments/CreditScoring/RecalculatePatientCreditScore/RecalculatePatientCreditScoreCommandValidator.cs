using FluentValidation;

namespace HealthPlatform.Application.Payments.CreditScoring.RecalculatePatientCreditScore;

public sealed class RecalculatePatientCreditScoreCommandValidator
    : AbstractValidator<RecalculatePatientCreditScoreCommand>
{
    public RecalculatePatientCreditScoreCommandValidator()
    {
        RuleFor(x => x.PatientId).NotEmpty();
    }
}
