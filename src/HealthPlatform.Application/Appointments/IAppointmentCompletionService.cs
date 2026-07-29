namespace HealthPlatform.Application.Appointments;

public interface IAppointmentCompletionService
{
    Task<bool> TryCompleteAsync(Guid appointmentId, DateTime completedAtUtc, CancellationToken ct);
}
