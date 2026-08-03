using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Appointments.ListPatientAppointments;

public sealed record PatientAppointmentDto(
    Guid AppointmentId,
    Guid DoctorId,
    Guid SlotId,
    DateTime ScheduledAtUtc,
    string Status,
    string ConsultationType,
    DateTime SlotHoldExpiresAtUtc);

public sealed record ListPatientAppointmentsQuery : IQuery<IReadOnlyList<PatientAppointmentDto>>;
