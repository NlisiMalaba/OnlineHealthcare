using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/dashboard")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminDashboardController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(AdminDashboardMetricsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminDashboardMetricsDto>> GetMetricsAsync(
        [FromQuery] DateOnly? date,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetAdminDashboardMetricsQuery(date), ct));
}
