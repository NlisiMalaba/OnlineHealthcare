using HealthPlatform.Domain.Identity;

namespace HealthPlatform.Application.Identity;

public interface ILabPartnerRepository
{
    Task<LabPartner?> GetByIdAsync(Guid labPartnerId, CancellationToken ct);

    Task<LabPartner?> GetByIdIncludingDeletedAsync(Guid labPartnerId, CancellationToken ct);

    Task AddAsync(LabPartner labPartner, CancellationToken ct);

    Task UpdateAsync(LabPartner labPartner, CancellationToken ct);
}
