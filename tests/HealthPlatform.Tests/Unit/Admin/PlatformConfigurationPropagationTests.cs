using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Admin.Configuration.EventHandlers;
using HealthPlatform.Application.Admin.Configuration.Notifications;
using HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Payments.Instalments;
using HealthPlatform.Application.Payments.Instalments.PreviewInstalmentPlan;
using HealthPlatform.Domain.Admin;
using HealthPlatform.Domain.Payments.Instalments;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Infrastructure.Admin;
using HealthPlatform.Tests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class PlatformConfigurationPropagationTests
{
    [Fact]
    public async Task Config_update_propagates_to_instalment_preview_consumer()
    {
        PlatformConfiguration? stored = null;
        var repository = new Mock<IPlatformConfigurationRepository>();
        repository
            .Setup(r => r.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => stored);
        repository
            .Setup(r => r.AddAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()))
            .Callback<PlatformConfiguration, CancellationToken>((configuration, _) => stored = configuration)
            .Returns(Task.CompletedTask);
        repository
            .Setup(r => r.UpdateAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var updateHandler = new UpdatePlatformConfigurationCommandHandler(
            repository.Object,
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            new FakeTimeProvider(new DateTime(2026, 8, 1, 16, 0, 0, DateTimeKind.Utc)));

        await updateHandler.Handle(
            new UpdatePlatformConfigurationCommand(
                Guid.CreateVersion7(),
                PlatformConfiguration.DefaultCreditBalanceWarningThresholdPercent,
                PlatformConfiguration.DefaultCreditRepaymentDueDays,
                InstalmentMinimumExpenseMinorUnits: 50_000,
                PlatformConfiguration.DefaultInstalmentLateFeeMinorUnits,
                InstalmentMaxInstalments: 4,
                PlatformConfiguration.DefaultInstalmentReminderLeadHours,
                PlatformConfiguration.DefaultInstalmentMissedPaymentGraceHours,
                PlatformConfiguration.DefaultEarlyCancellationWindowHours,
                PlatformConfiguration.DefaultLateCancellationRetentionPercentValue,
                PlatformConfiguration.DefaultProhibitedContentTerms.ToList()),
            CancellationToken.None);

        var provider = new PlatformConfigurationProvider(repository.Object);
        var previewHandler = new PreviewInstalmentPlanQueryHandler(provider);

        var aboveMax = await Assert.ThrowsAsync<DomainException>(() =>
            previewHandler.Handle(
                new PreviewInstalmentPlanQuery(
                    60_000,
                    InstalmentFrequency.Monthly,
                    6,
                    "USD",
                    new DateOnly(2026, 9, 1)),
                CancellationToken.None));
        Assert.Equal(InstalmentErrorCodes.InvalidInstalmentPlan, aboveMax.Code);

        var belowMinimum = await Assert.ThrowsAsync<DomainException>(() =>
            previewHandler.Handle(
                new PreviewInstalmentPlanQuery(
                    40_000,
                    InstalmentFrequency.Monthly,
                    2,
                    "USD",
                    new DateOnly(2026, 9, 1)),
                CancellationToken.None));
        Assert.Equal(InstalmentErrorCodes.ExpenseBelowThreshold, belowMinimum.Code);

        var live = await provider.GetAsync(CancellationToken.None);
        Assert.Equal(4, live.InstalmentMaxInstalments);
        Assert.Equal(50_000, live.InstalmentMinimumExpenseMinorUnits);
    }

    [Fact]
    public async Task Config_update_propagates_prohibited_terms_to_review_moderation()
    {
        PlatformConfiguration? stored = null;
        var repository = new Mock<IPlatformConfigurationRepository>();
        repository
            .Setup(r => r.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => stored);
        repository
            .Setup(r => r.AddAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()))
            .Callback<PlatformConfiguration, CancellationToken>((configuration, _) => stored = configuration)
            .Returns(Task.CompletedTask);
        repository
            .Setup(r => r.UpdateAsync(It.IsAny<PlatformConfiguration>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var updateHandler = new UpdatePlatformConfigurationCommandHandler(
            repository.Object,
            Mock.Of<IOutboxRepository>(),
            Mock.Of<IDomainEventPublisher>(),
            new FakeTimeProvider(new DateTime(2026, 8, 1, 16, 30, 0, DateTimeKind.Utc)));

        await updateHandler.Handle(
            new UpdatePlatformConfigurationCommand(
                Guid.CreateVersion7(),
                PlatformConfiguration.DefaultCreditBalanceWarningThresholdPercent,
                PlatformConfiguration.DefaultCreditRepaymentDueDays,
                PlatformConfiguration.DefaultInstalmentMinimumExpenseMinorUnits,
                PlatformConfiguration.DefaultInstalmentLateFeeMinorUnits,
                PlatformConfiguration.DefaultInstalmentMaxInstalments,
                PlatformConfiguration.DefaultInstalmentReminderLeadHours,
                PlatformConfiguration.DefaultInstalmentMissedPaymentGraceHours,
                PlatformConfiguration.DefaultEarlyCancellationWindowHours,
                PlatformConfiguration.DefaultLateCancellationRetentionPercentValue,
                ["custom banned phrase"]),
            CancellationToken.None);

        var provider = new PlatformConfigurationProvider(repository.Object);
        var live = await provider.GetAsync(CancellationToken.None);

        var review = DoctorReview.Submit(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            5,
            "This doctor used a custom banned phrase in chat.",
            DateTime.UtcNow,
            live.ProhibitedContentTerms);

        Assert.Equal(DoctorReviewStatus.Flagged, review.Status);
    }

    [Fact]
    public async Task PlatformConfigurationUpdatedNotificationHandler_logs_update_without_error()
    {
        var handler = new PlatformConfigurationUpdatedNotificationHandler(
            NullLogger<PlatformConfigurationUpdatedNotificationHandler>.Instance);

        await handler.Handle(
            new PlatformConfigurationUpdatedNotification(
                PlatformConfiguration.SingletonId,
                Guid.CreateVersion7(),
                new DateTime(2026, 8, 1, 17, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 8, 1, 17, 0, 0, DateTimeKind.Utc)),
            CancellationToken.None);
    }
}
