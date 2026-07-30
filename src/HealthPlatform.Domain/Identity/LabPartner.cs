using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.Identity.Events;
using HealthPlatform.Domain.ValueObjects;

namespace HealthPlatform.Domain.Identity;

public sealed class LabPartner : Entity
{
    private LabPartner()
    {
        Name = string.Empty;
        Code = string.Empty;
        Address = string.Empty;
        ContactEmail = string.Empty;
        ContactPhone = string.Empty;
    }

    public Guid UserId { get; private set; }

    public string Name { get; private set; }

    public string Code { get; private set; }

    public string Address { get; private set; }

    public GeoPoint? Location { get; private set; }

    public string ContactEmail { get; private set; }

    public string ContactPhone { get; private set; }

    public LabPartnerVerificationStatus VerificationStatus { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public static LabPartner Register(
        Guid labPartnerId,
        Guid userId,
        string name,
        string code,
        string address,
        GeoPoint? location,
        string contactEmail,
        string contactPhone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(contactEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(contactPhone);

        if (labPartnerId == Guid.Empty)
        {
            throw new ArgumentException("Lab partner id is required.", nameof(labPartnerId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        var labPartner = new LabPartner
        {
            Id = labPartnerId,
            UserId = userId,
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Address = address.Trim(),
            Location = location,
            ContactEmail = contactEmail.Trim().ToLowerInvariant(),
            ContactPhone = contactPhone.Trim(),
            VerificationStatus = LabPartnerVerificationStatus.Pending
        };

        labPartner.RaiseDomainEvent(new LabPartnerRegisteredDomainEvent(
            labPartner.Id,
            labPartner.UserId,
            labPartner.Name,
            labPartner.Code));

        return labPartner;
    }

    public void Approve()
    {
        EnsureNotDeactivated();

        if (VerificationStatus == LabPartnerVerificationStatus.Verified)
        {
            return;
        }

        VerificationStatus = LabPartnerVerificationStatus.Verified;
        Touch();
        RaiseDomainEvent(new LabPartnerAccountApprovedDomainEvent(Id, UserId, Name));
    }

    public void Suspend()
    {
        EnsureNotDeactivated();

        if (VerificationStatus == LabPartnerVerificationStatus.Suspended)
        {
            return;
        }

        if (VerificationStatus is not (LabPartnerVerificationStatus.Pending or LabPartnerVerificationStatus.Verified))
        {
            throw new InvalidLabPartnerAccountStatusException(VerificationStatus, "suspend");
        }

        VerificationStatus = LabPartnerVerificationStatus.Suspended;
        Touch();
        RaiseDomainEvent(new LabPartnerAccountSuspendedDomainEvent(Id, UserId, Name));
    }

    public void Deactivate()
    {
        EnsureNotDeactivated();

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        Touch();
        RaiseDomainEvent(new LabPartnerAccountDeactivatedDomainEvent(Id, UserId, Name));
    }

    private void EnsureNotDeactivated()
    {
        if (IsDeleted)
        {
            throw new AccountAlreadyDeactivatedException("LabPartner", Id);
        }
    }
}
