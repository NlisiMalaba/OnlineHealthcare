using MediatR;

namespace HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;

public sealed class ExportAdminAnalyticsReportQueryHandler(
    IAdminAnalyticsReportRepository analyticsReportRepository)
    : IRequestHandler<ExportAdminAnalyticsReportQuery, AdminAnalyticsCsvExportDto>
{
    public async Task<AdminAnalyticsCsvExportDto> Handle(
        ExportAdminAnalyticsReportQuery request,
        CancellationToken ct)
    {
        var fromUtc = request.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = request.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rangeLabel = $"{request.From:yyyy-MM-dd}_{request.To:yyyy-MM-dd}";

        return request.ReportType switch
        {
            AdminAnalyticsReportType.ConsultationVolumes => await ExportConsultationVolumesAsync(
                fromUtc, toUtcExclusive, rangeLabel, ct),
            AdminAnalyticsReportType.Revenue => await ExportRevenueAsync(
                fromUtc, toUtcExclusive, rangeLabel, ct),
            AdminAnalyticsReportType.UserGrowth => await ExportUserGrowthAsync(
                fromUtc, toUtcExclusive, rangeLabel, ct),
            AdminAnalyticsReportType.GeographicDistribution => await ExportGeographicDistributionAsync(
                fromUtc, toUtcExclusive, rangeLabel, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(request.ReportType))
        };
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportConsultationVolumesAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsReportRepository.GetConsultationVolumesAsync(fromUtc, toUtcExclusive, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeConsultationVolumes(rows),
            $"admin-consultation-volumes-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportRevenueAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsReportRepository.GetRevenueAsync(fromUtc, toUtcExclusive, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeRevenue(rows),
            $"admin-revenue-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportUserGrowthAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsReportRepository.GetUserGrowthAsync(fromUtc, toUtcExclusive, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeUserGrowth(rows),
            $"admin-user-growth-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportGeographicDistributionAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsReportRepository.GetGeographicDistributionAsync(fromUtc, toUtcExclusive, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeGeographicDistribution(rows),
            $"admin-geographic-distribution-{rangeLabel}.csv");
    }
}
