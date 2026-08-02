using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;

public sealed class GetDoctorRevenueAnalyticsQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IAnalyticsClient analyticsClient,
    TimeProvider timeProvider)
    : IRequestHandler<GetDoctorRevenueAnalyticsQuery, DoctorRevenueAnalyticsDto>
{
    public async Task<DoctorRevenueAnalyticsDto> Handle(
        GetDoctorRevenueAnalyticsQuery request,
        CancellationToken ct)
    {
        var doctor = await DoctorDashboardActorResolver.ResolveCurrentDoctorAsync(
            currentUser,
            doctorRepository,
            ct);

        var (from, to) = DoctorDashboardPolicies.ResolveAnalyticsRange(
            request.From,
            request.To,
            timeProvider.GetUtcNow().UtcDateTime);

        return await analyticsClient.GetDoctorRevenueAsync(doctor.Id, from, to, ct);
    }
}
