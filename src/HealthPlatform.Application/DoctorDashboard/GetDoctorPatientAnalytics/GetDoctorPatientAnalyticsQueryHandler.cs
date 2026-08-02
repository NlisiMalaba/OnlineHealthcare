using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;

public sealed class GetDoctorPatientAnalyticsQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IDoctorPatientAnalyticsRepository patientAnalyticsRepository,
    TimeProvider timeProvider)
    : IRequestHandler<GetDoctorPatientAnalyticsQuery, DoctorPatientAnalyticsDto>
{
    public async Task<DoctorPatientAnalyticsDto> Handle(
        GetDoctorPatientAnalyticsQuery request,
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

        var analytics = await patientAnalyticsRepository.GetPatientAnalyticsAsync(
            doctor.Id,
            fromUtc,
            toUtcExclusive,
            ct);

        return analytics.ToPatientAnalyticsDto(from, to);
    }
}
