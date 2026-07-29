using HealthPlatform.Application.Ratings;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Jobs;

/// <summary>
/// Hangfire job that recalculates a doctor's published rating summary and syncs search index.
/// </summary>
public sealed class DoctorRatingRecalculationJob(
    IDoctorRatingRecalculationService recalculationService,
    ILogger<DoctorRatingRecalculationJob> logger)
{
    public async Task RecalculateAsync(Guid doctorId, CancellationToken ct = default)
    {
        var changed = await recalculationService.RecalculateAsync(doctorId, ct);
        if (changed)
        {
            logger.LogInformation(
                "Recalculated published rating summary for doctor {DoctorId}.",
                doctorId);
        }
    }

    public void Recalculate(Guid doctorId) =>
        RecalculateAsync(doctorId, CancellationToken.None).GetAwaiter().GetResult();
}
