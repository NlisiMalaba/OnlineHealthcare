namespace HealthPlatform.Application.Admin.Analytics;

public interface IAdminAnalyticsReportRepository
{
    Task<IReadOnlyList<ConsultationVolumeRow>> GetConsultationVolumesAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);

    Task<IReadOnlyList<RevenueRow>> GetRevenueAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);

    Task<IReadOnlyList<UserGrowthRow>> GetUserGrowthAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);

    Task<IReadOnlyList<GeographicDistributionRow>> GetGeographicDistributionAsync(
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct);
}
