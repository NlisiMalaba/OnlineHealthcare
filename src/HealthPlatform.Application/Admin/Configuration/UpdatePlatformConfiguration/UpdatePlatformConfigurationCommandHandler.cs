using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Admin;
using MediatR;

namespace HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;

public sealed class UpdatePlatformConfigurationCommandHandler(
    IPlatformConfigurationRepository configurationRepository,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider)
    : IRequestHandler<UpdatePlatformConfigurationCommand, PlatformConfigurationDto>
{
    public async Task<PlatformConfigurationDto> Handle(
        UpdatePlatformConfigurationCommand request,
        CancellationToken ct)
    {
        var configuration = await configurationRepository.GetAsync(ct);
        var created = false;
        if (configuration is null)
        {
            configuration = PlatformConfiguration.CreateDefault();
            created = true;
        }

        try
        {
            configuration.Update(
                request.CreditBalanceWarningThresholdPercent,
                request.CreditDefaultRepaymentDueDays,
                request.InstalmentMinimumExpenseMinorUnits,
                request.InstalmentLateFeeMinorUnits,
                request.InstalmentMaxInstalments,
                request.InstalmentReminderLeadHours,
                request.InstalmentMissedPaymentGraceHours,
                request.EarlyCancellationWindowHours,
                request.DefaultLateCancellationRetentionPercent,
                request.ProhibitedContentTerms,
                request.UpdatedByAdminUserId,
                timeProvider.GetUtcNow().UtcDateTime);
        }
        catch (ArgumentException ex)
        {
            throw new DomainException(PlatformConfigurationErrorCodes.InvalidConfiguration, ex.Message);
        }

        if (created)
        {
            await configurationRepository.AddAsync(configuration, ct);
        }
        else
        {
            await configurationRepository.UpdateAsync(configuration, ct);
        }

        foreach (var domainEvent in configuration.DomainEvents.ToList())
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        configuration.ClearDomainEvents();
        return configuration.ToDto();
    }
}
