using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.HealthRecords.GetPatientHealthRecordForDoctor;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/doctors/me/patients")]
[Authorize(Policy = AuthorizationPolicies.Doctor)]
public sealed class DoctorPatientHealthRecordsController(ISender sender) : ControllerBase
{
    [HttpGet("{patientId:guid}/health-record")]
    [ProducesResponseType(typeof(PatientHealthRecordDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PatientHealthRecordDto>> GetHealthRecordAsync(
        Guid patientId,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetPatientHealthRecordForDoctorQuery(patientId), ct));
}
