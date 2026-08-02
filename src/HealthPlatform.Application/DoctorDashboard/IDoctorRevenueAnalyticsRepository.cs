namespace HealthPlatform.Application.DoctorDashboard;

public interface IDoctorRevenueAnalyticsRepository
{
    Task<DoctorRevenueAnalyticsReadModel> GetRevenueAnalyticsAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);
}
