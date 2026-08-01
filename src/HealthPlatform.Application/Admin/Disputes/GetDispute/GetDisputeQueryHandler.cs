using HealthPlatform.Application.Exceptions;
using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.GetDispute;

public sealed class GetDisputeQueryHandler(IAdminDisputeReadRepository disputeReadRepository)
    : IRequestHandler<GetDisputeQuery, DisputeDto>
{
    public async Task<DisputeDto> Handle(GetDisputeQuery request, CancellationToken ct)
    {
        var dispute = await disputeReadRepository.GetAsync(request.DisputeId, ct)
            ?? throw new NotFoundException(DisputeErrorCodes.DisputeNotFound, "Dispute was not found.");

        return dispute.ToDto();
    }
}
