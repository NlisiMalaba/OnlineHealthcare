using HealthPlatform.Application.Ratings;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingDoctorRatingRecalculationScheduler : IDoctorRatingRecalculationScheduler
{
    public List<Guid> ScheduledDoctorIds { get; } = [];

    public void ScheduleRecalculation(Guid doctorId) => ScheduledDoctorIds.Add(doctorId);
}
