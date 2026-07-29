using Hangfire;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Infrastructure.Jobs;

namespace HealthPlatform.Infrastructure.Ratings;

public sealed class HangfireDoctorRatingRecalculationScheduler : IDoctorRatingRecalculationScheduler
{
    public void ScheduleRecalculation(Guid doctorId) =>
        BackgroundJob.Schedule<DoctorRatingRecalculationJob>(
            job => job.Recalculate(doctorId),
            TimeSpan.FromMinutes(DoctorRatingPolicies.RecalculationDelayMinutes));
}
