using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Admin.Disputes.EventHandlers;
using HealthPlatform.Application.Admin.Disputes.Notifications;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class DisputeClosedNotificationHandlerTests
{
    [Fact]
    public async Task Handle_notifies_reporter_and_respondent()
    {
        var notifier = new Mock<IDisputeClosedNotifier>();
        var handler = new DisputeClosedNotificationHandler(
            notifier.Object,
            NullLogger<DisputeClosedNotificationHandler>.Instance);

        var disputeId = Guid.CreateVersion7();
        var reporterUserId = Guid.CreateVersion7();
        var respondentUserId = Guid.CreateVersion7();
        var closedAt = new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc);

        await handler.Handle(
            new DisputeClosedNotification(
                disputeId,
                reporterUserId,
                "patient",
                respondentUserId,
                "doctor",
                Guid.CreateVersion7(),
                "Resolved with refund.",
                closedAt,
                closedAt),
            CancellationToken.None);

        notifier.Verify(
            n => n.NotifyDisputeClosedAsync(
                reporterUserId,
                "patient",
                respondentUserId,
                "doctor",
                disputeId,
                "Resolved with refund.",
                closedAt,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
