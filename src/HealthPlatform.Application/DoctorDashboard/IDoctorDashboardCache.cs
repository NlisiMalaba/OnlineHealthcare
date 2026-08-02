namespace HealthPlatform.Application.DoctorDashboard;

public interface IDoctorDashboardCache
{
    Task<DoctorDashboardDto?> GetAsync(Guid doctorId, CancellationToken ct);

    Task SetAsync(Guid doctorId, DoctorDashboardDto dashboard, CancellationToken ct);

    Task InvalidateAsync(Guid doctorId, CancellationToken ct);
}
