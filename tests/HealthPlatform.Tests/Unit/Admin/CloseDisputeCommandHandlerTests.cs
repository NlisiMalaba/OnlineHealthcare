using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Admin.Disputes.CloseDispute;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Disputes;
using HealthPlatform.Domain.Disputes.Events;
using HealthPlatform.Domain.Events;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class CloseDisputeCommandHandlerTests
{
    [Fact]
    public async Task Handle_closes_open_dispute_publishes_event_and_notifies_via_outbox()
    {
        var reporterUserId = Guid.CreateVersion7();
        var respondentUserId = Guid.CreateVersion7();
        var adminUserId = Guid.CreateVersion7();
        var dispute = Dispute.Report(
            reporterUserId,
            DisputePartyType.Patient,
            respondentUserId,
            DisputePartyType.Doctor,
            "Billing issue",
            "Charged twice for consultation.");

        var repository = new Mock<IDisputeRepository>();
        repository.Setup(r => r.GetByIdAsync(dispute.Id, It.IsAny<CancellationToken>())).ReturnsAsync(dispute);
        repository.Setup(r => r.UpdateAsync(dispute, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var outbox = new Mock<IOutboxRepository>();
        var publisher = new Mock<IDomainEventPublisher>();
        var timeProvider = new FakeTimeProvider(new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc));

        var handler = new CloseDisputeCommandHandler(
            repository.Object,
            outbox.Object,
            publisher.Object,
            timeProvider);

        var result = await handler.Handle(
            new CloseDisputeCommand(dispute.Id, adminUserId, "Refunded duplicate charge."),
            CancellationToken.None);

        Assert.Equal("closed", result.Status);
        Assert.Equal(adminUserId, result.ClosedByAdminUserId);
        Assert.Contains("Refunded duplicate charge.", result.ResolutionNotes);
        Assert.Equal(DisputeStatus.Closed, dispute.Status);

        outbox.Verify(
            o => o.EnqueueAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
        publisher.Verify(
            p => p.PublishAsync(It.IsAny<DisputeClosedDomainEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_rejects_closing_already_closed_dispute()
    {
        var dispute = Dispute.Report(
            Guid.CreateVersion7(),
            DisputePartyType.Patient,
            Guid.CreateVersion7(),
            DisputePartyType.Pharmacy,
            "Delivery delay",
            "Order not delivered.");
        dispute.Close(
            Guid.CreateVersion7(),
            null,
            new DateTime(2026, 8, 1, 10, 0, 0, DateTimeKind.Utc));
        dispute.ClearDomainEvents();

        var repository = new Mock<IDisputeRepository>();
        repository.Setup(r => r.GetByIdAsync(dispute.Id, It.IsAny<CancellationToken>())).ReturnsAsync(dispute);

        var handler = new CloseDisputeCommandHandler(
            repository.Object,
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            new FakeTimeProvider(new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc)));

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(
                new CloseDisputeCommand(dispute.Id, Guid.CreateVersion7()),
                CancellationToken.None));

        Assert.Equal(DisputeErrorCodes.InvalidDisputeState, ex.Code);
    }
}
