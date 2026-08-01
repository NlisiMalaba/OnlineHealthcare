using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Disputes;
using MediatR;

namespace HealthPlatform.Application.Admin.Disputes.CloseDispute;

public sealed class CloseDisputeCommandHandler(
    IDisputeRepository disputeRepository,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider)
    : IRequestHandler<CloseDisputeCommand, DisputeDto>
{
    public async Task<DisputeDto> Handle(CloseDisputeCommand request, CancellationToken ct)
    {
        var dispute = await disputeRepository.GetByIdAsync(request.DisputeId, ct)
            ?? throw new NotFoundException(DisputeErrorCodes.DisputeNotFound, "Dispute was not found.");

        try
        {
            dispute.Close(
                request.ClosedByAdminUserId,
                request.ClosingNotes,
                timeProvider.GetUtcNow().UtcDateTime);
        }
        catch (DisputeClosureNotAllowedException)
        {
            throw new DomainException(
                DisputeErrorCodes.InvalidDisputeState,
                "Dispute cannot be closed from its current status.");
        }

        var events = dispute.DomainEvents.ToList();
        await disputeRepository.UpdateAsync(dispute, ct);

        foreach (var domainEvent in events)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        dispute.ClearDomainEvents();
        return dispute.ToDto();
    }
}
