using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;

public sealed record GetAdminDashboardMetricsQuery(DateOnly? MetricsDate = null)
    : IQuery<AdminDashboardMetricsDto>;
