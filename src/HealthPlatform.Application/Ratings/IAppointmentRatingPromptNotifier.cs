namespace HealthPlatform.Application.Ratings;

public interface IAppointmentRatingPromptNotifier
{
    Task NotifyRatingPromptAsync(
        Guid patientUserId,
        Guid doctorId,
        Guid appointmentId,
        CancellationToken ct);
}
