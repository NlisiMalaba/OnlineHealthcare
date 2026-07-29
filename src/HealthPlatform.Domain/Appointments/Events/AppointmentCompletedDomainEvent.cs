using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Appointments.Events;

public sealed record AppointmentCompletedDomainEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    DateTime CompletedAtUtc) : DomainEvent;
