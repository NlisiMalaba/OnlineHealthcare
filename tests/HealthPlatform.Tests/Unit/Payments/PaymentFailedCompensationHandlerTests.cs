using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Payments.EventHandlers;
using HealthPlatform.Application.Payments.Notifications;
using HealthPlatform.Tests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace HealthPlatform.Tests.Unit.Payments;

public sealed class PaymentFailedCompensationHandlerTests
{
    [Fact]
    public async Task Handle_schedules_compensation_at_retention_expiry()
    {
        var scheduler = new CapturingPaymentFailureCompensationScheduler();
        var handler = new PaymentFailedCompensationHandler(
            scheduler,
            NullLogger<PaymentFailedCompensationHandler>.Instance);

        var paymentId = Guid.CreateVersion7();
        var retentionExpiresAtUtc = new DateTime(2026, 8, 12, 12, 10, 0, DateTimeKind.Utc);
        var notification = new PaymentFailedNotification(
            paymentId,
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            null,
            null,
            "card_declined",
            "Declined.",
            retentionExpiresAtUtc,
            DateTime.UtcNow);

        await handler.Handle(notification, CancellationToken.None);

        var scheduled = Assert.Single(scheduler.Scheduled);
        Assert.Equal(paymentId, scheduled.PaymentId);
        Assert.Equal(retentionExpiresAtUtc, scheduled.RunAtUtc);
    }
}
