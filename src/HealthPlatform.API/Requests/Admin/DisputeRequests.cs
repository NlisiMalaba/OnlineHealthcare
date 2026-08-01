namespace HealthPlatform.API.Requests.Admin;

public sealed class CreateDisputeRequest
{
    public Guid ReporterUserId { get; init; }

    public required string ReporterPartyType { get; init; }

    public Guid RespondentUserId { get; init; }

    public required string RespondentPartyType { get; init; }

    public required string Subject { get; init; }

    public required string Description { get; init; }
}

public sealed class AddDisputeResolutionNotesRequest
{
    public required string Notes { get; init; }
}

public sealed class CloseDisputeRequest
{
    public string? ClosingNotes { get; init; }
}
