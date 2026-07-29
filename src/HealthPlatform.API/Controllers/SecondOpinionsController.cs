using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.SecondOpinions;
using HealthPlatform.Application.SecondOpinions;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/second-opinions")]
public sealed class SecondOpinionsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(SecondOpinionDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SecondOpinionDto>> RequestAsync(
        [FromBody] RequestSecondOpinionRequest request,
        CancellationToken ct)
    {
        var secondOpinion = await sender.Send(SecondOpinionCommandMapper.ToRequestCommand(request), ct);
        return Created($"/api/v1/second-opinions/{secondOpinion.Id}", secondOpinion);
    }

    [HttpPost("{secondOpinionId:guid}/respond")]
    [Authorize(Policy = AuthorizationPolicies.Doctor)]
    [ProducesResponseType(typeof(SecondOpinionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SecondOpinionDto>> RespondAsync(
        Guid secondOpinionId,
        [FromBody] RespondToSecondOpinionRequest request,
        CancellationToken ct) =>
        Ok(await sender.Send(SecondOpinionCommandMapper.ToRespondCommand(secondOpinionId, request), ct));
}
