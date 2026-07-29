using HealthPlatform.Application.Appointments.Notifications;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Ratings;
using MediatR;

namespace HealthPlatform.Application.Ratings.EventHandlers;

public sealed class AppointmentCompletedRatingPromptNotificationHandler(
    IPatientRepository patientRepository,
    IAppointmentRatingPromptNotifier notifier)
    : INotificationHandler<AppointmentCompletedNotification>
{
    public async Task Handle(AppointmentCompletedNotification notification, CancellationToken ct)
    {
        var patient = await patientRepository.GetByIdAsync(notification.PatientId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        await notifier.NotifyRatingPromptAsync(
            patient.UserId,
            notification.DoctorId,
            notification.AppointmentId,
            ct);
    }
}
