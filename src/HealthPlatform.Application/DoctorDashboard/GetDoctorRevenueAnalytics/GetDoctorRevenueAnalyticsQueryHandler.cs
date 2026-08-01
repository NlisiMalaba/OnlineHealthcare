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

        var (from, to) = ResolveRange(request, timeProvider.GetUtcNow().UtcDateTime);
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var analytics = await revenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctor.Id,
            fromUtc,
            toUtcExclusive,
            ct);

        return analytics.ToRevenueAnalyticsDto(from, to);
    }

    private static (DateOnly From, DateOnly To) ResolveRange(
        GetDoctorRevenueAnalyticsQuery request,
        DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        var to = request.To ?? today;
        var from = request.From
            ?? to.AddDays(-(DoctorDashboardPolicies.DefaultRevenueRangeDays - 1));
        return (from, to);
    }
}
