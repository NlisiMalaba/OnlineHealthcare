namespace HealthPlatform.Application.Ratings;

public interface IDoctorRatingRecalculationService
{
    Task<bool> RecalculateAsync(Guid doctorId, CancellationToken ct);
}
