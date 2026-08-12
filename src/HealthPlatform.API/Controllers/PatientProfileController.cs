using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.Identity;
using HealthPlatform.Application.Identity.GetPatientProfile;
using HealthPlatform.Application.Identity.RequestPatientAccountErasure;
using HealthPlatform.Application.Identity.UpdatePatientProfile;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/identity/patients/me")]
[Authorize(Policy = AuthorizationPolicies.Patient)]
public sealed class PatientProfileController(ISender sender) : ControllerBase
{
    [HttpGet("profile")]
    [ProducesResponseType(typeof(PatientProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientProfileDto>> GetProfileAsync(CancellationToken ct) =>
        Ok(await sender.Send(new GetPatientProfileQuery(), ct));

    [HttpPatch("profile")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(PatientProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientProfileDto>> UpdateProfileAsync(
        [FromForm] UpdatePatientProfileRequest request,
        CancellationToken ct)
    {
        var command = UpdatePatientProfileCommandMapper.ToCommand(request);
        return Ok(await sender.Send(command, ct));
    }

    /// <summary>
    /// GDPR right-to-erasure: soft-deletes the patient account and anonymizes PII,
    /// subject to legal retention holds (e.g. future appointments, pending payments).
    /// </summary>
    [HttpDelete]
    [ProducesResponseType(typeof(PatientAccountErasureDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PatientAccountErasureDto>> RequestAccountErasureAsync(
        CancellationToken ct) =>
        Ok(await sender.Send(new RequestPatientAccountErasureCommand(), ct));
}
