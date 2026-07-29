using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/doctors")]
public sealed class PublishedDoctorReviewsController(ISender sender) : ControllerBase
{
    [HttpGet("{doctorId:guid}/reviews")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<DoctorReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DoctorReviewDto>>> ListPublishedAsync(
        Guid doctorId,
        CancellationToken ct) =>
        Ok(await sender.Send(new ListPublishedDoctorReviewsQuery(doctorId), ct));
}
