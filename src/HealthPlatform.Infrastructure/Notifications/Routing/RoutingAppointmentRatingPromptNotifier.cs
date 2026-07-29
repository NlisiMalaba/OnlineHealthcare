using HealthPlatform.Application.Notifications;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Infrastructure.Notifications.Routing;

namespace HealthPlatform.Infrastructure.Notifications.Routing;

public sealed class RoutingAppointmentRatingPromptNotifier(INotificationDispatcher dispatcher)
    : IAppointmentRatingPromptNotifier
{
    public async Task NotifyRatingPromptAsync(
        Guid patientUserId,
        Guid doctorId,
        Guid appointmentId,
        CancellationToken ct)
    {
        var data = new Dictionary<string, string>
        {
            ["appointment_id"] = appointmentId.ToString(),
            ["doctor_id"] = doctorId.ToString()
        };

        await NotificationRoutingSupport.DispatchToUserAsync(
            dispatcher,
            patientUserId,
            NotificationRecipientType.Patient,
            NotificationEventTypes.AppointmentRatingPrompt,
            NotificationCriticality.Standard,
            "Rate your consultation",
            "Your consultation is complete. Please rate your doctor.",
            data,
            ct);
    }
}
