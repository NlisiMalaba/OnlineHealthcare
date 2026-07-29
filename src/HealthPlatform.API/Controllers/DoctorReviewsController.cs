using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/appointments")]
public sealed class DoctorReviewsController(ISender sender) : ControllerBase
{
    [HttpPost("{appointmentId:guid}/rating")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(DoctorReviewDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<DoctorReviewDto>> SubmitAsync(
        Guid appointmentId,
        [FromBody] SubmitDoctorReviewRequest request,
        CancellationToken ct)
    {
        var review = await sender.Send(DoctorReviewCommandMapper.ToSubmitCommand(appointmentId, request), ct);
        return Created($"/api/v1/appointments/{appointmentId}/rating", review);
    }
}
