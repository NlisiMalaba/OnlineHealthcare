using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;

public sealed record ExportAdminAnalyticsReportQuery(
    AdminAnalyticsReportType ReportType,
    DateOnly From,
    DateOnly To) : IQuery<AdminAnalyticsCsvExportDto>;
