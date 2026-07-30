using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Admin.Accounts.ApproveAdminAccount;
using HealthPlatform.Application.Admin.Accounts.DeactivateAdminAccount;
using HealthPlatform.Application.Admin.Accounts.GetAdminAccount;
using HealthPlatform.Application.Admin.Accounts.ListAdminAccounts;
using HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/accounts")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminAccountsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(AdminAccountListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminAccountListDto>> ListAsync(
        [FromQuery] string? accountType,
        [FromQuery] string? status,
        [FromQuery] bool includeDeactivated = false,
        [FromQuery] int page = AdminAccountPolicies.DefaultPage,
        [FromQuery] int pageSize = AdminAccountPolicies.DefaultPageSize,
        CancellationToken ct = default)
    {
        AdminAccountType? parsedType = null;
        if (!string.IsNullOrWhiteSpace(accountType))
        {
            if (!AdminAccountMappings.TryParseAccountType(accountType, out var type))
            {
                return ValidationProblem(detail: "accountType must be doctor, pharmacy, or lab-partner.");
            }

            parsedType = type;
        }

        var result = await sender.Send(
            new ListAdminAccountsQuery(parsedType, status, includeDeactivated, page, pageSize),
            ct);
        return Ok(result);
    }

    [HttpGet("{accountType}/{accountId:guid}")]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminAccountDto>> GetAsync(
        string accountType,
        Guid accountId,
        CancellationToken ct)
    {
        if (!AdminAccountMappings.TryParseAccountType(accountType, out var type))
        {
            return ValidationProblem(detail: "accountType must be doctor, pharmacy, or lab-partner.");
        }

        return Ok(await sender.Send(new GetAdminAccountQuery(type, accountId), ct));
    }

    [HttpPost("{accountType}/{accountId:guid}/approve")]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminAccountDto>> ApproveAsync(
        string accountType,
        Guid accountId,
        CancellationToken ct)
    {
        if (!AdminAccountMappings.TryParseAccountType(accountType, out var type))
        {
            return ValidationProblem(detail: "accountType must be doctor, pharmacy, or lab-partner.");
        }

        return Ok(await sender.Send(new ApproveAdminAccountCommand(type, accountId), ct));
    }

    [HttpPost("{accountType}/{accountId:guid}/suspend")]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminAccountDto>> SuspendAsync(
        string accountType,
        Guid accountId,
        CancellationToken ct)
    {
        if (!AdminAccountMappings.TryParseAccountType(accountType, out var type))
        {
            return ValidationProblem(detail: "accountType must be doctor, pharmacy, or lab-partner.");
        }

        return Ok(await sender.Send(new SuspendAdminAccountCommand(type, accountId), ct));
    }

    [HttpPost("{accountType}/{accountId:guid}/deactivate")]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminAccountDto>> DeactivateAsync(
        string accountType,
        Guid accountId,
        CancellationToken ct)
    {
        if (!AdminAccountMappings.TryParseAccountType(accountType, out var type))
        {
            return ValidationProblem(detail: "accountType must be doctor, pharmacy, or lab-partner.");
        }

        return Ok(await sender.Send(new DeactivateAdminAccountCommand(type, accountId), ct));
    }
}
