using MediatR;

namespace HealthPlatform.Application.Admin.Accounts.ListAdminAccounts;

public sealed class ListAdminAccountsQueryHandler(IAdminAccountReadRepository accountReadRepository)
    : IRequestHandler<ListAdminAccountsQuery, AdminAccountListDto>
{
    public async Task<AdminAccountListDto> Handle(ListAdminAccountsQuery request, CancellationToken ct)
    {
        var (items, totalCount) = await accountReadRepository.ListAsync(
            request.AccountType,
            request.Status,
            request.IncludeDeactivated,
            request.Page,
            request.PageSize,
            ct);

        return new AdminAccountListDto(
            items.Select(item => item.ToDto()).ToList(),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
