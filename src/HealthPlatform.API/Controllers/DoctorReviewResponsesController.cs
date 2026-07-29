using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/doctor-reviews")]
public sealed class DoctorReviewResponsesController(ISender sender) : ControllerBase
{
    [HttpPost("{reviewId:guid}/respond")]
    [Authorize(Policy = AuthorizationPolicies.Doctor)]
    [ProducesResponseType(typeof(DoctorReviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorReviewDto>> RespondAsync(
        Guid reviewId,
        [FromBody] RespondToDoctorReviewRequest request,
        CancellationToken ct) =>
        Ok(await sender.Send(DoctorReviewCommandMapper.ToRespondCommand(reviewId, request), ct));
}
