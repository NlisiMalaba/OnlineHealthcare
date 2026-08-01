using MediatR;

namespace HealthPlatform.Application.Admin.LicenseVerifications.ListPendingLicenseVerifications;

public sealed class ListPendingLicenseVerificationsQueryHandler(
    IAdminLicenseVerificationQueueReadRepository queueReadRepository)
    : IRequestHandler<ListPendingLicenseVerificationsQuery, PendingLicenseVerificationListDto>
{
    public async Task<PendingLicenseVerificationListDto> Handle(
        ListPendingLicenseVerificationsQuery request,
        CancellationToken ct)
    {
        var (items, totalCount) = await queueReadRepository.ListPendingAsync(
            request.Page,
            request.PageSize,
            ct);

        return new PendingLicenseVerificationListDto(
            items.Select(item => item.ToDto()).ToList(),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
