using MediatR;

namespace HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;

public sealed class GetAdminDashboardMetricsQueryHandler(
    IAdminDashboardRepository dashboardRepository,
    TimeProvider timeProvider)
    : IRequestHandler<GetAdminDashboardMetricsQuery, AdminDashboardMetricsDto>
{
    public async Task<AdminDashboardMetricsDto> Handle(
        GetAdminDashboardMetricsQuery request,
        CancellationToken ct)
    {
        var metricsDate = request.MetricsDate
            ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var metrics = await dashboardRepository.GetMetricsAsync(metricsDate, ct);
        return metrics.ToMetricsDto(metricsDate);
    }
}
