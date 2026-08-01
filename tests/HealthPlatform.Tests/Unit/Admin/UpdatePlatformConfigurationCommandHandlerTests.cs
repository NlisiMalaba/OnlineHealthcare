using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Admin;
using HealthPlatform.Domain.Admin.Events;
using HealthPlatform.Domain.Events;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class UpdatePlatformConfigurationCommandHandlerTests
{
    [Fact]
    public async Task Handle_creates_default_row_updates_values_and_publishes_event()
    {
        var repository = new Mock<IPlatformConfigurationRepository>();
        repository
            .Setup(r => r.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlatformConfiguration?)null);
        repository
            .Setup(r => r.AddAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var outbox = new Mock<IOutboxRepository>();
        var publisher = new Mock<IDomainEventPublisher>();
        var timeProvider = new FakeTimeProvider(new DateTime(2026, 8, 1, 14, 0, 0, DateTimeKind.Utc));
        var adminUserId = Guid.CreateVersion7();

        var handler = new UpdatePlatformConfigurationCommandHandler(
            repository.Object,
            outbox.Object,
            publisher.Object,
            timeProvider);

        var result = await handler.Handle(
            new UpdatePlatformConfigurationCommand(
                adminUserId,
                65,
                14,
                20_000,
                900,
                8,
                18,
                48,
                3,
                25,
                ["scammer", "new term"]),
            CancellationToken.None);

        Assert.Equal(65, result.CreditBalanceWarningThresholdPercent);
        Assert.Equal(3, result.EarlyCancellationWindowHours);
        Assert.Contains("new term", result.ProhibitedContentTerms);
        Assert.Equal(adminUserId, result.UpdatedByAdminUserId);

        repository.Verify(
            r => r.AddAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()),
            Times.Once);
        outbox.Verify(
            o => o.EnqueueAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
        publisher.Verify(
            p => p.PublishAsync(It.IsAny<PlatformConfigurationUpdatedDomainEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
