using System.Security.Claims;
using HealthPlatform.API.Requests.Admin;
using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Admin.Configuration.GetPlatformConfiguration;
using HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/platform-configuration")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminPlatformConfigurationController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PlatformConfigurationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlatformConfigurationDto>> GetAsync(CancellationToken ct) =>
        Ok(await sender.Send(new GetPlatformConfigurationQuery(), ct));

    [HttpPut]
    [ProducesResponseType(typeof(PlatformConfigurationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlatformConfigurationDto>> UpdateAsync(
        [FromBody] UpdatePlatformConfigurationRequest request,
        CancellationToken ct)
    {
        var adminUserId = GetRequiredUserId();
        return Ok(await sender.Send(
            new UpdatePlatformConfigurationCommand(
                adminUserId,
                request.CreditBalanceWarningThresholdPercent,
                request.CreditDefaultRepaymentDueDays,
                request.InstalmentMinimumExpenseMinorUnits,
                request.InstalmentLateFeeMinorUnits,
                request.InstalmentMaxInstalments,
                request.InstalmentReminderLeadHours,
                request.InstalmentMissedPaymentGraceHours,
                request.EarlyCancellationWindowHours,
                request.DefaultLateCancellationRetentionPercent,
                request.ProhibitedContentTerms),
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
}
