namespace HealthPlatform.Application.Admin.Disputes;

public interface IAdminDisputeReadRepository
{
    Task<(IReadOnlyList<DisputeReadModel> Items, int TotalCount)> ListAsync(
        string? status,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<DisputeReadModel?> GetAsync(Guid disputeId, CancellationToken ct);
}
