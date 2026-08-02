using MediatR;

namespace HealthPlatform.Application.Appointments.Notifications;

public sealed record AppointmentCancelledNotification(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    Guid SlotId,
    DateTime ScheduledAtUtc,
    DateTime CancelledAtUtc,
    bool IsEarlyCancellation,
    DateTime OccurredAtUtc) : INotification;
