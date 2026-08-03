using FluentValidation;

namespace HealthPlatform.Application.Appointments.ListPatientAppointments;

public sealed class ListPatientAppointmentsQueryValidator : AbstractValidator<ListPatientAppointmentsQuery>
{
    public ListPatientAppointmentsQueryValidator()
    {
    }
}
