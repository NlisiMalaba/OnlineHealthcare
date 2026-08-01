using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Disputes.AddDisputeResolutionNotes;

public sealed record AddDisputeResolutionNotesCommand(Guid DisputeId, string Notes) : ICommand<DisputeDto>;
