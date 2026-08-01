using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Disputes.GetDispute;

public sealed record GetDisputeQuery(Guid DisputeId) : IQuery<DisputeDto>;
