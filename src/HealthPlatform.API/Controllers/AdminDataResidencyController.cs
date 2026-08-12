using HealthPlatform.Application.Compliance.GetDataResidency;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/data-residency")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminDataResidencyController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Returns the deployment's configured database and encryption-key regions
    /// (platform operator data residency settings).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(DataResidencyDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DataResidencyDto>> GetAsync(CancellationToken ct) =>
        Ok(await sender.Send(new GetDataResidencyQuery(), ct));
}
