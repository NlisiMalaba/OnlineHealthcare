using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;
using HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/doctor/dashboard")]
[Authorize(Policy = AuthorizationPolicies.Doctor)]
public sealed class DoctorDashboardController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DoctorDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorDashboardDto>> GetDashboardAsync(CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorDashboardQuery(), ct));

    [HttpGet("revenue")]
    [ProducesResponseType(typeof(DoctorRevenueAnalyticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorRevenueAnalyticsDto>> GetRevenueAnalyticsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorRevenueAnalyticsQuery(from, to), ct));

    [HttpGet("patients")]
    [ProducesResponseType(typeof(DoctorPatientAnalyticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorPatientAnalyticsDto>> GetPatientAnalyticsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorPatientAnalyticsQuery(from, to), ct));
}
