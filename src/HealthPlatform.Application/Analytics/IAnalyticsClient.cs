using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.DoctorDashboard;

namespace HealthPlatform.Application.Analytics;

public interface IAnalyticsClient
{
    Task<IReadOnlyList<ConsultationVolumeRow>> GetConsultationVolumesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct);

    Task<IReadOnlyList<RevenueRow>> GetRevenueAsync(
        DateOnly from,
        DateOnly to,
        Guid? doctorId,
        CancellationToken ct);

    Task<IReadOnlyList<UserGrowthRow>> GetUserGrowthAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct);

    Task<IReadOnlyList<GeographicDistributionRow>> GetGeographicDistributionAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct);

    Task<DoctorRevenueAnalyticsDto> GetDoctorRevenueAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct);

    Task<DoctorPatientAnalyticsDto> GetDoctorPatientsAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct);
}
