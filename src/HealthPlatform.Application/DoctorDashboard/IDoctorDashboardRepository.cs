namespace HealthPlatform.Application.DoctorDashboard;

public interface IDoctorDashboardRepository
{
    Task<DoctorDashboardReadModel> GetDashboardAsync(Guid doctorId, DateTime asOfUtc, CancellationToken ct);
}
