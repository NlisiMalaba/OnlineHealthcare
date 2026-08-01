using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Disputes.CloseDispute;

public sealed record CloseDisputeCommand(
    Guid DisputeId,
    Guid ClosedByAdminUserId,
    string? ClosingNotes = null) : ICommand<DisputeDto>;
