using HealthPlatform.API.Requests.Admin;
using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Admin.Disputes.AddDisputeResolutionNotes;
using HealthPlatform.Application.Admin.Disputes.CloseDispute;
using HealthPlatform.Application.Admin.Disputes.CreateDispute;
using HealthPlatform.Application.Admin.Disputes.GetDispute;
using HealthPlatform.Application.Admin.Disputes.ListDisputes;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Disputes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/disputes")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminDisputesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DisputeListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DisputeListDto>> ListAsync(
        [FromQuery] string? status,
        [FromQuery] int page = AdminDisputePolicies.DefaultPage,
        [FromQuery] int pageSize = AdminDisputePolicies.DefaultPageSize,
        CancellationToken ct = default) =>
        Ok(await sender.Send(new ListDisputesQuery(status, page, pageSize), ct));

    [HttpGet("{disputeId:guid}")]
    [ProducesResponseType(typeof(DisputeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DisputeDto>> GetAsync(Guid disputeId, CancellationToken ct) =>
        Ok(await sender.Send(new GetDisputeQuery(disputeId), ct));

    [HttpPost]
    [ProducesResponseType(typeof(DisputeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DisputeDto>> CreateAsync(
        [FromBody] CreateDisputeRequest request,
        CancellationToken ct)
    {
        if (!TryParsePartyType(request.ReporterPartyType, out var reporterPartyType)
            || !TryParsePartyType(request.RespondentPartyType, out var respondentPartyType))
        {
            return ValidationProblem(detail: "Party type must be patient, doctor, or pharmacy.");
        }

        return Ok(await sender.Send(
            new CreateDisputeCommand(
                request.ReporterUserId,
                reporterPartyType,
                request.RespondentUserId,
                respondentPartyType,
                request.Subject,
                request.Description),
            ct));
    }

    [HttpPost("{disputeId:guid}/notes")]
    [ProducesResponseType(typeof(DisputeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DisputeDto>> AddNotesAsync(
        Guid disputeId,
        [FromBody] AddDisputeResolutionNotesRequest request,
        CancellationToken ct) =>
        Ok(await sender.Send(new AddDisputeResolutionNotesCommand(disputeId, request.Notes), ct));

    [HttpPost("{disputeId:guid}/close")]
    [ProducesResponseType(typeof(DisputeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DisputeDto>> CloseAsync(
        Guid disputeId,
        [FromBody] CloseDisputeRequest? request,
        CancellationToken ct)
    {
        var adminUserId = GetRequiredUserId();
        return Ok(await sender.Send(
            new CloseDisputeCommand(disputeId, adminUserId, request?.ClosingNotes),
            ct));
    }

    private Guid GetRequiredUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(raw, out var userId) || userId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Authenticated admin user id is required.");
        }

        return userId;
    }

    private static bool TryParsePartyType(string? value, out DisputePartyType partyType)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "patient":
                partyType = DisputePartyType.Patient;
                return true;
            case "doctor":
                partyType = DisputePartyType.Doctor;
                return true;
            case "pharmacy":
                partyType = DisputePartyType.Pharmacy;
                return true;
            default:
                partyType = default;
                return false;
        }
    }
}
