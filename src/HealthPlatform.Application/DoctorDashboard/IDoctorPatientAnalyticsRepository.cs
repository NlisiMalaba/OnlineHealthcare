namespace HealthPlatform.Application.DoctorDashboard;

public interface IDoctorPatientAnalyticsRepository
{
    Task<DoctorPatientAnalyticsReadModel> GetPatientAnalyticsAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);
}
