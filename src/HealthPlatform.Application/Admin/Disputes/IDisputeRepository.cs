using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes;

public interface IDisputeRepository
{
    Task AddAsync(Dispute dispute, CancellationToken ct);

    Task<Dispute?> GetByIdAsync(Guid disputeId, CancellationToken ct);

    Task UpdateAsync(Dispute dispute, CancellationToken ct);
}
