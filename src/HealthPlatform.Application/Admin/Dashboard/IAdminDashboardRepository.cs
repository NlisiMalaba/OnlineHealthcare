namespace HealthPlatform.Application.Admin.Dashboard;

public interface IAdminDashboardRepository
{
    Task<AdminDashboardMetricsReadModel> GetMetricsAsync(DateOnly metricsDateUtc, CancellationToken ct);
}
