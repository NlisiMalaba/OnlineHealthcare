using HealthPlatform.API.Requests.Internal;
using HealthPlatform.API.Security;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using HealthPlatform.Application.MentalHealth.CrisisProtocol.TriggerCrisisProtocolFromAiCallback;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/internal/mental-health/crisis-protocol")]
[AllowAnonymous]
[InternalApiKey]
public sealed class InternalCrisisProtocolController(ISender sender) : ControllerBase
{
    [HttpPost("trigger")]
    [ProducesResponseType(typeof(CrisisProtocolDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CrisisProtocolDto>> TriggerAsync(
        [FromBody] TriggerCrisisProtocolFromAiCallbackRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new TriggerCrisisProtocolFromAiCallbackCommand(
                request.PatientId,
                request.Source,
                request.MatchedKeywords),
            ct);
        return Ok(result);
    }
}
