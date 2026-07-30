namespace HealthPlatform.Application.Admin.Accounts;

public sealed record AdminAccountSummaryReadModel(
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
