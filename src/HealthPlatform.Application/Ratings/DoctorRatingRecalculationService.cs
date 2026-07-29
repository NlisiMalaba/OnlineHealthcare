using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Search;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.Ratings;

public sealed class DoctorRatingRecalculationService(
    IDoctorRepository doctorRepository,
    IDoctorReviewRepository doctorReviewRepository,
    ISearchService searchService)
    : IDoctorRatingRecalculationService
{
    public async Task<bool> RecalculateAsync(Guid doctorId, CancellationToken ct)
    {
        var doctor = await doctorRepository.GetByIdAsync(doctorId, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");

        var summary = await doctorReviewRepository.GetPublishedRatingSummaryAsync(doctorId, ct);
        var changed = doctor.ApplyRatingSummary(summary.AverageRating, summary.TotalReviews);
        if (!changed)
        {
            return false;
        }

        await doctorRepository.UpdateAsync(doctor, ct);

        if (doctor.VerificationStatus == DoctorVerificationStatus.Verified)
        {
            await searchService.UpsertDoctorAsync(doctorId, ct);
        }

        return true;
    }
}
