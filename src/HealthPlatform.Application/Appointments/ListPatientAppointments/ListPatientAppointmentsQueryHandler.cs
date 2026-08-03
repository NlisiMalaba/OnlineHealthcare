using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.Appointments.ListPatientAppointments;

public sealed class ListPatientAppointmentsQueryHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IAppointmentRepository appointmentRepository)
    : IRequestHandler<ListPatientAppointmentsQuery, IReadOnlyList<PatientAppointmentDto>>
{
    public async Task<IReadOnlyList<PatientAppointmentDto>> Handle(
        ListPatientAppointmentsQuery request,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        var patient = await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        var appointments = await appointmentRepository.ListByPatientIdAsync(patient.Id, ct);
        return appointments
            .OrderByDescending(a => a.ScheduledAtUtc)
            .Select(a => new PatientAppointmentDto(
                a.Id,
                a.DoctorId,
                a.SlotId,
                a.ScheduledAtUtc,
                a.Status.ToString(),
                a.ConsultationType.ToString(),
                a.SlotHoldExpiresAtUtc))
            .ToList();
    }
}
