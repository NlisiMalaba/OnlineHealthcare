using HealthPlatform.Domain.Disputes;
using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.CreateDispute;

public sealed class CreateDisputeCommandHandler(IDisputeRepository disputeRepository)
    : IRequestHandler<CreateDisputeCommand, DisputeDto>
{
    public async Task<DisputeDto> Handle(CreateDisputeCommand request, CancellationToken ct)
    {
        var dispute = Dispute.Report(
            request.ReporterUserId,
            request.ReporterPartyType,
            request.RespondentUserId,
            request.RespondentPartyType,
            request.Subject,
            request.Description);

        await disputeRepository.AddAsync(dispute, ct);
        return dispute.ToDto();
    }
}
