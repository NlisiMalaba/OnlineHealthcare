using HealthPlatform.Application.Exceptions;
using HealthPlatform.Domain.Disputes;
using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.AddDisputeResolutionNotes;

public sealed class AddDisputeResolutionNotesCommandHandler(IDisputeRepository disputeRepository)
    : IRequestHandler<AddDisputeResolutionNotesCommand, DisputeDto>
{
    public async Task<DisputeDto> Handle(AddDisputeResolutionNotesCommand request, CancellationToken ct)
    {
        var dispute = await disputeRepository.GetByIdAsync(request.DisputeId, ct)
            ?? throw new NotFoundException(DisputeErrorCodes.DisputeNotFound, "Dispute was not found.");

        try
        {
            dispute.AddResolutionNotes(request.Notes);
        }
        catch (DisputeNotesNotAllowedException)
        {
            throw new DomainException(
                DisputeErrorCodes.InvalidDisputeState,
                "Resolution notes cannot be added to a closed dispute.");
        }

        await disputeRepository.UpdateAsync(dispute, ct);
        return dispute.ToDto();
    }
}
