using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Admin.Disputes.EventHandlers;
using HealthPlatform.Application.Admin.Disputes.Notifications;
using HealthPlatform.Application.Notifications;
using HealthPlatform.Infrastructure.Notifications.Routing;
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

public sealed class RoutingDisputeClosedNotifierTests
{
    [Fact]
    public async Task NotifyDisputeClosedAsync_dispatches_to_all_parties()
    {
        var dispatcher = new Mock<INotificationDispatcher>();
        dispatcher
            .Setup(d => d.DispatchAsync(It.IsAny<NotificationDispatchRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NotificationDispatchResult([]));

        var notifier = new RoutingDisputeClosedNotifier(dispatcher.Object);
        var reporterUserId = Guid.CreateVersion7();
        var respondentUserId = Guid.CreateVersion7();
        var disputeId = Guid.CreateVersion7();
        var closedAt = new DateTime(2026, 8, 1, 15, 0, 0, DateTimeKind.Utc);

        await notifier.NotifyDisputeClosedAsync(
            reporterUserId,
            "patient",
            respondentUserId,
            "pharmacy",
            disputeId,
            "Order refunded.",
            closedAt,
            CancellationToken.None);

        dispatcher.Verify(
            d => d.DispatchAsync(
                It.Is<NotificationDispatchRequest>(request =>
                    request.UserId == reporterUserId
                    && request.RecipientType == NotificationRecipientType.Patient
                    && request.EventType == NotificationEventTypes.DisputeClosed),
                It.IsAny<CancellationToken>()),
            Times.Once);

        dispatcher.Verify(
            d => d.DispatchAsync(
                It.Is<NotificationDispatchRequest>(request =>
                    request.UserId == respondentUserId
                    && request.RecipientType == NotificationRecipientType.Pharmacy
                    && request.EventType == NotificationEventTypes.DisputeClosed),
                It.IsAny<CancellationToken>()),
            Times.Once);

        dispatcher.Verify(
            d => d.DispatchAsync(It.IsAny<NotificationDispatchRequest>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }
}
