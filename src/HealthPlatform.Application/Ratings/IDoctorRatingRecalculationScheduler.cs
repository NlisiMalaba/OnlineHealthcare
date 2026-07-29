namespace HealthPlatform.Application.Ratings;

public interface IDoctorRatingRecalculationScheduler
{
    void ScheduleRecalculation(Guid doctorId);
}
