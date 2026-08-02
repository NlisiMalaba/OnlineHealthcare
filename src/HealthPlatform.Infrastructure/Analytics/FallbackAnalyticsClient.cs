using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.DoctorDashboard;

namespace HealthPlatform.Infrastructure.Analytics;

/// <summary>
/// EF-backed analytics when HealthPlatform.AI is not configured.
/// </summary>
public sealed class FallbackAnalyticsClient(
    IAdminAnalyticsReportRepository adminAnalyticsReportRepository,
    IDoctorRevenueAnalyticsRepository doctorRevenueAnalyticsRepository,
    IDoctorPatientAnalyticsRepository doctorPatientAnalyticsRepository) : IAnalyticsClient
{
    public Task<IReadOnlyList<ConsultationVolumeRow>> GetConsultationVolumesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        return adminAnalyticsReportRepository.GetConsultationVolumesAsync(fromUtc, toUtcExclusive, ct);
    }

    public async Task<IReadOnlyList<RevenueRow>> GetRevenueAsync(
        DateOnly from,
        DateOnly to,
        Guid? doctorId,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        if (doctorId is null)
        {
            return await adminAnalyticsReportRepository.GetRevenueAsync(fromUtc, toUtcExclusive, ct);
        }

        var analytics = await doctorRevenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctorId.Value,
            fromUtc,
            toUtcExclusive,
            ct);

        return analytics.Payments
            .GroupBy(payment => new
            {
                PeriodDate = DateOnly.FromDateTime(payment.CompletedAtUtc),
                payment.Currency
            })
            .OrderBy(group => group.Key.PeriodDate)
            .ThenBy(group => group.Key.Currency, StringComparer.Ordinal)
            .Select(group => new RevenueRow(
                group.Key.PeriodDate,
                group.Key.Currency,
                group.Count(),
                group.Sum(payment => payment.AmountMinorUnits)))
            .ToList();
    }

    public Task<IReadOnlyList<UserGrowthRow>> GetUserGrowthAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        return adminAnalyticsReportRepository.GetUserGrowthAsync(fromUtc, toUtcExclusive, ct);
    }

    public Task<IReadOnlyList<GeographicDistributionRow>> GetGeographicDistributionAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        return adminAnalyticsReportRepository.GetGeographicDistributionAsync(fromUtc, toUtcExclusive, ct);
    }

    public async Task<DoctorRevenueAnalyticsDto> GetDoctorRevenueAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        var analytics = await doctorRevenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctorId,
            fromUtc,
            toUtcExclusive,
            ct);
        return analytics.ToRevenueAnalyticsDto(from, to);
    }

    public async Task<DoctorPatientAnalyticsDto> GetDoctorPatientsAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var (fromUtc, toUtcExclusive) = ToUtcBounds(from, to);
        var analytics = await doctorPatientAnalyticsRepository.GetPatientAnalyticsAsync(
            doctorId,
            fromUtc,
            toUtcExclusive,
            ct);
        return analytics.ToPatientAnalyticsDto(from, to);
    }

    private static (DateTime FromUtc, DateTime ToUtcExclusive) ToUtcBounds(DateOnly from, DateOnly to) =>
        (
            from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
}
