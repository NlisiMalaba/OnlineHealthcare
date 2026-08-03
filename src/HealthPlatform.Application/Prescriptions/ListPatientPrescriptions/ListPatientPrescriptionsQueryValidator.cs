using FluentValidation;

namespace HealthPlatform.Application.Prescriptions.ListPatientPrescriptions;

public sealed class ListPatientPrescriptionsQueryValidator : AbstractValidator<ListPatientPrescriptionsQuery>
{
    public ListPatientPrescriptionsQueryValidator()
    {
    }
}
