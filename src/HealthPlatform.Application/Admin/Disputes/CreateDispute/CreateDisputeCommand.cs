using HealthPlatform.Application.Behaviors;
using HealthPlatform.Domain.Disputes;

namespace HealthPlatform.Application.Admin.Disputes.CreateDispute;

public sealed record CreateDisputeCommand(
    Guid ReporterUserId,
    DisputePartyType ReporterPartyType,
    Guid RespondentUserId,
    DisputePartyType RespondentPartyType,
    string Subject,
    string Description) : ICommand<DisputeDto>;
