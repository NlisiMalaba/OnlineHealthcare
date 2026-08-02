using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Appointments.Notifications;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.EventHandlers;

public sealed class InvalidateDoctorDashboardOnAppointmentConfirmedNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<AppointmentConfirmedNotification>
{
    public Task Handle(AppointmentConfirmedNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnAppointmentCompletedNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<AppointmentCompletedNotification>
{
    public Task Handle(AppointmentCompletedNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnAppointmentCancelledNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<AppointmentCancelledNotification>
{
    public Task Handle(AppointmentCancelledNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnAppointmentRescheduledNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<AppointmentRescheduledNotification>
{
    public Task Handle(AppointmentRescheduledNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnPaymentCompletedNotificationHandler(
    IAppointmentRepository appointmentRepository,
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<PaymentCompletedNotification>
{
    public async Task Handle(PaymentCompletedNotification notification, CancellationToken ct)
    {
        var appointment = await appointmentRepository.GetByIdAsync(notification.AppointmentId, ct);
        if (appointment is null)
        {
            return;
        }

        await dashboardCache.InvalidateAsync(appointment.DoctorId, ct);
    }
}
