using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.LicenseVerifications.ListPendingLicenseVerifications;

public sealed record ListPendingLicenseVerificationsQuery(
    int Page = AdminLicenseVerificationPolicies.DefaultPage,
    int PageSize = AdminLicenseVerificationPolicies.DefaultPageSize)
    : IQuery<PendingLicenseVerificationListDto>;
