using HealthPlatform.Application.Auth;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.Admin.Accounts.SuspendAdminAccount;

public sealed class SuspendAdminAccountCommandHandler(
    IDoctorRepository doctorRepository,
    IPharmacyRepository pharmacyRepository,
    ILabPartnerRepository labPartnerRepository,
    IUserLoginAccessService userLoginAccessService,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    IAdminAccountReadRepository accountReadRepository)
    : IRequestHandler<SuspendAdminAccountCommand, AdminAccountDto>
{
    public async Task<AdminAccountDto> Handle(SuspendAdminAccountCommand request, CancellationToken ct)
    {
        try
        {
            switch (request.AccountType)
            {
                case AdminAccountType.Doctor:
                    await SuspendDoctorAsync(request.AccountId, ct);
                    break;
                case AdminAccountType.Pharmacy:
                    await SuspendPharmacyAsync(request.AccountId, ct);
                    break;
                case AdminAccountType.LabPartner:
                    await SuspendLabPartnerAsync(request.AccountId, ct);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(request.AccountType));
            }
        }
        catch (AccountAlreadyDeactivatedException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.AccountAlreadyDeactivated,
                "Deactivated accounts cannot be suspended.");
        }
        catch (InvalidDoctorVerificationStatusException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.InvalidAccountState,
                "Doctor account cannot be suspended from its current status.");
        }
        catch (InvalidPharmacyAccountStatusException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.InvalidAccountState,
                "Pharmacy account cannot be suspended from its current status.");
        }
        catch (InvalidLabPartnerAccountStatusException)
        {
            throw new DomainException(
                AdminAccountErrorCodes.InvalidAccountState,
                "Lab partner account cannot be suspended from its current status.");
        }

        var account = await accountReadRepository.GetAsync(request.AccountType, request.AccountId, ct)
            ?? throw new NotFoundException(
                AdminAccountErrorCodes.AccountNotFound,
                "Account was not found.");

        return account.ToDto();
    }

    private async Task SuspendDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        var doctor = await doctorRepository.GetByIdAsync(doctorId, ct)
            ?? throw new NotFoundException(IdentityErrorCodes.DoctorNotFound, "Doctor was not found.");

        doctor.Suspend();
        await PersistAndPublishAsync(doctor.DomainEvents, async () =>
        {
            await doctorRepository.UpdateAsync(doctor, ct);
            doctor.ClearDomainEvents();
        }, ct);
        await userLoginAccessService.RestrictLoginAsync(doctor.UserId, ct);
    }

    private async Task SuspendPharmacyAsync(Guid pharmacyId, CancellationToken ct)
    {
        var pharmacy = await pharmacyRepository.GetByIdAsync(pharmacyId, ct)
            ?? throw new NotFoundException(IdentityErrorCodes.PharmacyNotFound, "Pharmacy was not found.");

        pharmacy.Suspend();
        await PersistAndPublishAsync(pharmacy.DomainEvents, async () =>
        {
            await pharmacyRepository.UpdateAsync(pharmacy, ct);
            pharmacy.ClearDomainEvents();
        }, ct);
        await userLoginAccessService.RestrictLoginAsync(pharmacy.UserId, ct);
    }

    private async Task SuspendLabPartnerAsync(Guid labPartnerId, CancellationToken ct)
    {
        var labPartner = await labPartnerRepository.GetByIdAsync(labPartnerId, ct)
            ?? throw new NotFoundException(IdentityErrorCodes.LabPartnerNotFound, "Lab partner was not found.");

        labPartner.Suspend();
        await PersistAndPublishAsync(labPartner.DomainEvents, async () =>
        {
            await labPartnerRepository.UpdateAsync(labPartner, ct);
            labPartner.ClearDomainEvents();
        }, ct);
        await userLoginAccessService.RestrictLoginAsync(labPartner.UserId, ct);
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
