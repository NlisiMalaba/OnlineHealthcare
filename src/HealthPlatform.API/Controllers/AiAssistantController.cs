using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.AiAssistant;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/ai-assistant")]
[Authorize(Policy = AuthorizationPolicies.Patient)]
public sealed class AiAssistantController(ISender sender) : ControllerBase
{
    [HttpPost("symptom-check")]
    [ProducesResponseType(typeof(SymptomCheckResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SymptomCheckResultDto>> RunSymptomCheckAsync(
        [FromBody] RunSymptomCheckRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(AiAssistantCommandMapper.ToRunSymptomCheckCommand(request), ct);
        return Ok(result);
    }

    [HttpPost("ask")]
    [ProducesResponseType(typeof(AskAiAssistantResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AskAiAssistantResultDto>> AskAsync(
        [FromBody] AskAiAssistantRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(AiAssistantCommandMapper.ToAskAiAssistantCommand(request), ct);
        return Ok(result);
    }

    [HttpGet("interactions")]
    [ProducesResponseType(typeof(IReadOnlyList<AiInteractionLogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AiInteractionLogDto>>> ListInteractionsAsync(
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        CancellationToken ct) =>
        Ok(await sender.Send(new ListAiInteractionLogsQuery(fromUtc, toUtc), ct));
}
