using FluentValidation;

namespace HealthPlatform.Application.Appointments.AvailabilitySlots;

public sealed class ListPublicDoctorAvailabilitySlotsQueryValidator
    : AbstractValidator<ListPublicDoctorAvailabilitySlotsQuery>
{
    public ListPublicDoctorAvailabilitySlotsQueryValidator()
    {
        RuleFor(query => query.DoctorId).NotEmpty();
    }
}
