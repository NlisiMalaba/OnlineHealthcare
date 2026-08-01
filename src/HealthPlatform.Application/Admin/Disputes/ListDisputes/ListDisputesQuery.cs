using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Disputes.ListDisputes;

public sealed record ListDisputesQuery(
    string? Status = null,
    int Page = AdminDisputePolicies.DefaultPage,
    int PageSize = AdminDisputePolicies.DefaultPageSize) : IQuery<DisputeListDto>;
