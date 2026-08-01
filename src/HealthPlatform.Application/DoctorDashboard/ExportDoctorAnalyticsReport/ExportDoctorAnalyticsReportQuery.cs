using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.DoctorDashboard.ExportDoctorAnalyticsReport;

public sealed record ExportDoctorAnalyticsReportQuery(
    DoctorAnalyticsReportType ReportType,
    DateOnly From,
    DateOnly To) : IQuery<DoctorAnalyticsCsvExportDto>;
