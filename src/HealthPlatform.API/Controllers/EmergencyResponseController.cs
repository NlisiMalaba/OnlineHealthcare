using HealthPlatform.API.Requests.EmergencyResponse;
using HealthPlatform.Application.EmergencyResponse;
using HealthPlatform.Application.EmergencyResponse.HandleIotCollapseDetection;
using HealthPlatform.Application.EmergencyResponse.ResolveEmergencyAlert;
using HealthPlatform.Application.EmergencyResponse.TriggerManualSos;
using HealthPlatform.Application.EmergencyResponse.UpdateSosLocation;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/emergency")]
public sealed class EmergencyResponseController(ISender sender) : ControllerBase
{
    [HttpPost("sos")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(SosAlertResultDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SosAlertResultDto>> TriggerManualSosAsync(
        [FromBody] TriggerManualSosRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new TriggerManualSosCommand(request.Latitude, request.Longitude, request.TriggerReason),
            ct);

        return Created($"/api/v1/emergency/alerts/{result.Alert.Id}", result);
    }

    [HttpPost("alerts/{alertId:guid}/location")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(EmergencyAlertDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<EmergencyAlertDto>> UpdateLocationAsync(
        Guid alertId,
        [FromBody] UpdateSosLocationRequest request,
        CancellationToken ct) =>
        Ok(await sender.Send(
            new UpdateSosLocationCommand(alertId, request.Latitude, request.Longitude),
            ct));

    [HttpPost("alerts/{alertId:guid}/resolve")]
    [Authorize(Policy = AuthorizationPolicies.Admin)]
    [ProducesResponseType(typeof(EmergencyAlertDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<EmergencyAlertDto>> ResolveAsync(
        Guid alertId,
        [FromBody] ResolveEmergencyAlertRequest request,
        CancellationToken ct) =>
        Ok(await sender.Send(
            new ResolveEmergencyAlertCommand(alertId, request.RespondingParty, request.Outcome),
            ct));

    /// <summary>
    /// Scaffold endpoint for the future IoT adapter (collapse detection).
    /// Not wired to live devices in this phase.
    /// </summary>
    [HttpPost("iot/collapse")]
    [Authorize(Policy = AuthorizationPolicies.Admin)]
    [ProducesResponseType(typeof(SosAlertResultDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SosAlertResultDto>> HandleIotCollapseAsync(
        [FromBody] HandleIotCollapseDetectionRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new HandleIotCollapseDetectionCommand(
                request.PatientId,
                request.TriggerReason,
                request.BiometricReadingType,
                request.ReadingValue,
                request.Latitude,
                request.Longitude),
            ct);

        return Created($"/api/v1/emergency/alerts/{result.Alert.Id}", result);
    }
}
