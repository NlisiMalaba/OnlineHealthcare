using HealthPlatform.Application.Exceptions;
using MediatR;

namespace HealthPlatform.Application.Admin.Accounts.GetAdminAccount;

public sealed class GetAdminAccountQueryHandler(IAdminAccountReadRepository accountReadRepository)
    : IRequestHandler<GetAdminAccountQuery, AdminAccountDto>
{
    public async Task<AdminAccountDto> Handle(GetAdminAccountQuery request, CancellationToken ct)
    {
        var account = await accountReadRepository.GetAsync(request.AccountType, request.AccountId, ct)
            ?? throw new NotFoundException(
                AdminAccountErrorCodes.AccountNotFound,
                "Account was not found.");

        return account.ToDto();
    }
}
