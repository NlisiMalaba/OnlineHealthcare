namespace HealthPlatform.Application.Admin.LicenseVerifications;

public interface IAdminLicenseVerificationQueueReadRepository
{
    Task<(IReadOnlyList<PendingLicenseVerificationReadModel> Items, int TotalCount)> ListPendingAsync(
        int page,
        int pageSize,
        CancellationToken ct);
}
