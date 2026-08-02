using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.GetDoctorDashboard;

public sealed class GetDoctorDashboardQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IDoctorDashboardRepository dashboardRepository,
    IDoctorDashboardCache dashboardCache,
    TimeProvider timeProvider)
    : IRequestHandler<GetDoctorDashboardQuery, DoctorDashboardDto>
{
    public async Task<DoctorDashboardDto> Handle(GetDoctorDashboardQuery request, CancellationToken ct)
    {
        var doctor = await DoctorDashboardActorResolver.ResolveCurrentDoctorAsync(
            currentUser,
            doctorRepository,
            ct);

        var cached = await dashboardCache.GetAsync(doctor.Id, ct);
        if (cached is not null)
        {
            return cached;
        }

        var asOfUtc = timeProvider.GetUtcNow().UtcDateTime;
        var readModel = await dashboardRepository.GetDashboardAsync(doctor.Id, asOfUtc, ct);
        var dashboard = readModel.ToDashboardDto(asOfUtc);
        await dashboardCache.SetAsync(doctor.Id, dashboard, ct);
        return dashboard;
    }
}
