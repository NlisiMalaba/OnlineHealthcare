namespace HealthPlatform.Application.Admin.Accounts;

public interface IAdminAccountReadRepository
{
    Task<(IReadOnlyList<AdminAccountSummaryReadModel> Items, int TotalCount)> ListAsync(
        AdminAccountType? accountType,
        string? status,
        bool includeDeactivated,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<AdminAccountSummaryReadModel?> GetAsync(
        AdminAccountType accountType,
        Guid accountId,
        CancellationToken ct);
}
