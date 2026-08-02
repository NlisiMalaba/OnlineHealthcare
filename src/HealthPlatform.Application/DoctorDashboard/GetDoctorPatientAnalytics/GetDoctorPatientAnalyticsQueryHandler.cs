using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;

public sealed class GetDoctorPatientAnalyticsQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IAnalyticsClient analyticsClient,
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

        return await analyticsClient.GetDoctorPatientsAsync(doctor.Id, from, to, ct);
    }
}
