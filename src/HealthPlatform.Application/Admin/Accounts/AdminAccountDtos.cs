namespace HealthPlatform.Application.Admin.Accounts;

public sealed record AdminAccountDto(
    AdminAccountType AccountType,
    Guid AccountId,
    Guid UserId,
    string DisplayName,
    string Email,
    string PhoneNumber,
    string Status,
    string? RejectionReason,
    bool IsDeactivated,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record AdminAccountListDto(
    IReadOnlyList<AdminAccountDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
