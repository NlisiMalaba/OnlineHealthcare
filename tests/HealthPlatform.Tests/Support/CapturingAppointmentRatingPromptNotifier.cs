using HealthPlatform.Application.Ratings;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingAppointmentRatingPromptNotifier : IAppointmentRatingPromptNotifier
{
    public List<AppointmentRatingPromptCall> Calls { get; } = [];

    public Task NotifyRatingPromptAsync(
        Guid patientUserId,
        Guid doctorId,
        Guid appointmentId,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        Calls.Add(new AppointmentRatingPromptCall(patientUserId, doctorId, appointmentId));
        return Task.CompletedTask;
    }

    public sealed record AppointmentRatingPromptCall(
        Guid PatientUserId,
        Guid DoctorId,
        Guid AppointmentId);
}
