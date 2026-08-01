using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;

public sealed class GetDoctorRevenueAnalyticsQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IDoctorRevenueAnalyticsRepository revenueAnalyticsRepository,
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
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var analytics = await revenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctor.Id,
            fromUtc,
            toUtcExclusive,
            ct);

        return analytics.ToRevenueAnalyticsDto(from, to);
    }
}
