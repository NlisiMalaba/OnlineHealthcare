using HealthPlatform.Application.Analytics;
using MediatR;

namespace HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;

public sealed class ExportAdminAnalyticsReportQueryHandler(IAnalyticsClient analyticsClient)
    : IRequestHandler<ExportAdminAnalyticsReportQuery, AdminAnalyticsCsvExportDto>
{
    public async Task<AdminAnalyticsCsvExportDto> Handle(
        ExportAdminAnalyticsReportQuery request,
        CancellationToken ct)
    {
        var rangeLabel = $"{request.From:yyyy-MM-dd}_{request.To:yyyy-MM-dd}";

        return request.ReportType switch
        {
            AdminAnalyticsReportType.ConsultationVolumes => await ExportConsultationVolumesAsync(
                request.From, request.To, rangeLabel, ct),
            AdminAnalyticsReportType.Revenue => await ExportRevenueAsync(
                request.From, request.To, rangeLabel, ct),
            AdminAnalyticsReportType.UserGrowth => await ExportUserGrowthAsync(
                request.From, request.To, rangeLabel, ct),
            AdminAnalyticsReportType.GeographicDistribution => await ExportGeographicDistributionAsync(
                request.From, request.To, rangeLabel, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(request.ReportType))
        };
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportConsultationVolumesAsync(
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsClient.GetConsultationVolumesAsync(from, to, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeConsultationVolumes(rows),
            $"admin-consultation-volumes-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportRevenueAsync(
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsClient.GetRevenueAsync(from, to, doctorId: null, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeRevenue(rows),
            $"admin-revenue-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportUserGrowthAsync(
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsClient.GetUserGrowthAsync(from, to, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeUserGrowth(rows),
            $"admin-user-growth-{rangeLabel}.csv");
    }

    private async Task<AdminAnalyticsCsvExportDto> ExportGeographicDistributionAsync(
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var rows = await analyticsClient.GetGeographicDistributionAsync(from, to, ct);
        return new AdminAnalyticsCsvExportDto(
            AdminAnalyticsCsvSerializer.SerializeGeographicDistribution(rows),
            $"admin-geographic-distribution-{rangeLabel}.csv");
    }
}
