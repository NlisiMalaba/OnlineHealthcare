using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;

public sealed class ListPublishedDoctorReviewsQueryHandler(
    IDoctorRepository doctorRepository,
    IDoctorReviewRepository doctorReviewRepository)
    : IRequestHandler<ListPublishedDoctorReviewsQuery, IReadOnlyList<DoctorReviewDto>>
{
    public async Task<IReadOnlyList<DoctorReviewDto>> Handle(
        ListPublishedDoctorReviewsQuery request,
        CancellationToken ct)
    {
        _ = await doctorRepository.GetByIdAsync(request.DoctorId, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");

        var reviews = await doctorReviewRepository.ListPublishedByDoctorIdAsync(request.DoctorId, ct);
        return reviews.Select(review => review.ToDto()).ToList();
    }
}
