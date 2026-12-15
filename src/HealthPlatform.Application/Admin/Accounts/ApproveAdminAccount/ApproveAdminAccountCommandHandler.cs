using HealthPlatform.Application.Auth;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.Admin.Accounts.ApproveAdminAccount;

public sealed class ApproveAdminAccountCommandHandler(
    IDoctorRepository doctorRepository,
    ILicenseVerificationWorkflow licenseVerificationWorkflow,
    IUserLoginAccessService userLoginAccessService,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    IAdminAccountReadRepository accountReadRepository)
    : IRequestHandler<ApproveAdminAccountCommand, AdminAccountDto>
{
    public async Task<AdminAccountDto> Handle(ApproveAdminAccountCommand request, CancellationToken ct)
    {
        try
        {
            await ApproveDoctorAsync(request.AccountId, ct);
        }
        catch (AccountAlreadyDeactivatedException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.AccountAlreadyDeactivated,
                "Deactivated accounts cannot be approved.");
        }
        catch (InvalidDoctorVerificationStatusException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.InvalidAccountState,
                "Doctor account cannot be approved from its current status.");
        }

        var account = await accountReadRepository.GetAsync(request.AccountType, request.AccountId, ct)
            ?? throw new NotFoundException(
                AdminAccountErrorCodes.AccountNotFound,
                "Account was not found.");

        return account.ToDto();
    }

    private async Task ApproveDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        var doctor = await doctorRepository.GetByIdAsync(doctorId, ct)
            ?? throw new NotFoundException(IdentityErrorCodes.DoctorNotFound, "Doctor was not found.");

        if (doctor.VerificationStatus == DoctorVerificationStatus.Pending)
        {
            await licenseVerificationWorkflow.VerifyAsync(doctorId, ct);
            await userLoginAccessService.RestoreLoginAsync(doctor.UserId, ct);
            return;
        }

        doctor.ApproveAccount();
        await PersistAndPublishAsync(doctor.DomainEvents, async () =>
        {
            await doctorRepository.UpdateAsync(doctor, ct);
            doctor.ClearDomainEvents();
        }, ct);
        await userLoginAccessService.RestoreLoginAsync(doctor.UserId, ct);
    }

    private async Task PersistAndPublishAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        Func<Task> persist,
        CancellationToken ct)
    {
        var events = domainEvents.ToList();
        await persist();
        foreach (var domainEvent in events)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }
    }
}
