using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Ratings;
using MediatR;

namespace HealthPlatform.Application.Ratings.RespondToDoctorReview;

public sealed class RespondToDoctorReviewCommandHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IDoctorReviewRepository doctorReviewRepository,
    IPlatformConfigurationProvider platformConfigurationProvider,
    TimeProvider timeProvider)
    : IRequestHandler<RespondToDoctorReviewCommand, DoctorReviewDto>
{
    public async Task<DoctorReviewDto> Handle(RespondToDoctorReviewCommand request, CancellationToken ct)
    {
        var doctor = await ResolveDoctorAsync(ct);
        var review = await doctorReviewRepository.GetByIdAsync(request.ReviewId, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.ReviewNotFound,
                "Review was not found.");

        if (review.DoctorId != doctor.Id)
        {
            throw new AccessDeniedException(
                DoctorReviewErrorCodes.ReviewResponseAccessDenied,
                "Only the reviewed doctor can respond to this review.");
        }

        var platformConfiguration = await platformConfigurationProvider.GetAsync(ct);
        var respondedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        try
        {
            review.AddPublicResponse(
                request.ResponseText,
                respondedAtUtc,
                platformConfiguration.ProhibitedContentTerms);
        }
        catch (DoctorReviewPublicResponseNotAllowedException ex)
        {
            throw new DomainException(
                DoctorReviewErrorCodes.ReviewResponseNotAllowed,
                ex.Message);
        }

        await doctorReviewRepository.UpdateAsync(review, ct);
        return review.ToDto();
    }

    private async Task<Domain.Identity.Doctor> ResolveDoctorAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await doctorRepository.GetByUserIdWithSlotsAsync(userId, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");
    }
}
