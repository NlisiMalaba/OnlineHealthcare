using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.ListDisputes;

public sealed class ListDisputesQueryHandler(IAdminDisputeReadRepository disputeReadRepository)
    : IRequestHandler<ListDisputesQuery, DisputeListDto>
{
    public async Task<DisputeListDto> Handle(ListDisputesQuery request, CancellationToken ct)
    {
        var (items, totalCount) = await disputeReadRepository.ListAsync(
            request.Status,
            request.Page,
            request.PageSize,
            ct);

        return new DisputeListDto(
            items.Select(item => item.ToDto()).ToList(),
            request.Page,
            request.PageSize,
            totalCount);
    }
}
