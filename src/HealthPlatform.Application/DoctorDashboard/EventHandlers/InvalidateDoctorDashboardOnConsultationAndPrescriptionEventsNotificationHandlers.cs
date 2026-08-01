using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Application.Prescriptions.Notifications;
using HealthPlatform.Application.Telemedicine.Notifications;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.EventHandlers;

public sealed class InvalidateDoctorDashboardOnTelemedicineSessionEndedNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<TelemedicineSessionEndedNotification>
{
    public Task Handle(TelemedicineSessionEndedNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnPrescriptionIssuedNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<PrescriptionIssuedNotification>
{
    public Task Handle(PrescriptionIssuedNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnPrescriptionCancelledNotificationHandler(
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<PrescriptionCancelledNotification>
{
    public Task Handle(PrescriptionCancelledNotification notification, CancellationToken ct) =>
        dashboardCache.InvalidateAsync(notification.DoctorId, ct);
}

public sealed class InvalidateDoctorDashboardOnPrescriptionDispensedNotificationHandler(
    IPrescriptionRepository prescriptionRepository,
    IDoctorDashboardCache dashboardCache)
    : INotificationHandler<PrescriptionDispensedNotification>
{
    public async Task Handle(PrescriptionDispensedNotification notification, CancellationToken ct)
    {
        var prescription = await prescriptionRepository.GetByIdAsync(notification.PrescriptionId, ct);
        if (prescription is null)
        {
            return;
        }

        await dashboardCache.InvalidateAsync(prescription.DoctorId, ct);
    }
}
