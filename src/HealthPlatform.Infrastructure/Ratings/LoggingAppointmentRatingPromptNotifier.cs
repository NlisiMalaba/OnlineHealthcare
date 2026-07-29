using HealthPlatform.Application.Ratings;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Ratings;

public sealed class LoggingAppointmentRatingPromptNotifier(
    ILogger<LoggingAppointmentRatingPromptNotifier> logger)
    : IAppointmentRatingPromptNotifier
{
    public Task NotifyRatingPromptAsync(
        Guid patientUserId,
        Guid doctorId,
        Guid appointmentId,
        CancellationToken ct)
    {
        logger.LogInformation(
            "Rating prompt for patient user {PatientUserId}, doctor {DoctorId}, appointment {AppointmentId}.",
            patientUserId,
            doctorId,
            appointmentId);

        return Task.CompletedTask;
    }
}
