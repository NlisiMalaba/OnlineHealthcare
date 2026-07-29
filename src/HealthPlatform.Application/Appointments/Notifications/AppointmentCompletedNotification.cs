using MediatR;

namespace HealthPlatform.Application.Appointments.Notifications;

public sealed record AppointmentCompletedNotification(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    DateTime CompletedAtUtc,
    DateTime OccurredAtUtc) : INotification;
