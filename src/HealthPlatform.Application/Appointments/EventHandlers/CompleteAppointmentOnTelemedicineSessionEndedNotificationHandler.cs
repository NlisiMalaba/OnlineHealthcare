using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Telemedicine.Notifications;
using MediatR;

namespace HealthPlatform.Application.Appointments.EventHandlers;

public sealed class CompleteAppointmentOnTelemedicineSessionEndedNotificationHandler(
    IAppointmentCompletionService appointmentCompletionService)
    : INotificationHandler<TelemedicineSessionEndedNotification>
{
    public Task Handle(TelemedicineSessionEndedNotification notification, CancellationToken ct) =>
        appointmentCompletionService.TryCompleteAsync(notification.AppointmentId, notification.EndedAtUtc, ct);
}
