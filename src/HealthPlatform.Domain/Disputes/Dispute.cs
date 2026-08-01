using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.Disputes.Events;

namespace HealthPlatform.Domain.Disputes;

public sealed class Dispute : Entity
{
    public const int MaxSubjectLength = 200;
    public const int MaxDescriptionLength = 4000;
    public const int MaxResolutionNotesLength = 4000;

    private Dispute()
    {
        Subject = string.Empty;
        Description = string.Empty;
    }

    public Guid ReporterUserId { get; private set; }

    public DisputePartyType ReporterPartyType { get; private set; }

    public Guid RespondentUserId { get; private set; }

    public DisputePartyType RespondentPartyType { get; private set; }

    public string Subject { get; private set; }

    public string Description { get; private set; }

    public string? ResolutionNotes { get; private set; }

    public DisputeStatus Status { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }

    public Guid? ClosedByAdminUserId { get; private set; }

    public static Dispute Report(
        Guid reporterUserId,
        DisputePartyType reporterPartyType,
        Guid respondentUserId,
        DisputePartyType respondentPartyType,
        string subject,
        string description)
    {
        if (reporterUserId == Guid.Empty)
        {
            throw new ArgumentException("Reporter user id is required.", nameof(reporterUserId));
        }

        if (respondentUserId == Guid.Empty)
        {
            throw new ArgumentException("Respondent user id is required.", nameof(respondentUserId));
        }

        if (reporterUserId == respondentUserId)
        {
            throw new ArgumentException("Reporter and respondent must be different users.", nameof(respondentUserId));
        }

        if (!Enum.IsDefined(reporterPartyType))
        {
            throw new ArgumentOutOfRangeException(nameof(reporterPartyType));
        }

        if (!Enum.IsDefined(respondentPartyType))
        {
            throw new ArgumentOutOfRangeException(nameof(respondentPartyType));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject is required.", nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required.", nameof(description));
        }

        var trimmedSubject = subject.Trim();
        var trimmedDescription = description.Trim();

        if (trimmedSubject.Length > MaxSubjectLength)
        {
            throw new ArgumentException($"Subject cannot exceed {MaxSubjectLength} characters.", nameof(subject));
        }

        if (trimmedDescription.Length > MaxDescriptionLength)
        {
            throw new ArgumentException(
                $"Description cannot exceed {MaxDescriptionLength} characters.",
                nameof(description));
        }

        return new Dispute
        {
            Id = Guid.CreateVersion7(),
            ReporterUserId = reporterUserId,
            ReporterPartyType = reporterPartyType,
            RespondentUserId = respondentUserId,
            RespondentPartyType = respondentPartyType,
            Subject = trimmedSubject,
            Description = trimmedDescription,
            Status = DisputeStatus.Open
        };
    }

    public void AddResolutionNotes(string notes)
    {
        if (Status != DisputeStatus.Open)
        {
            throw new DisputeNotesNotAllowedException(Id, Status);
        }

        if (string.IsNullOrWhiteSpace(notes))
        {
            throw new ArgumentException("Resolution notes are required.", nameof(notes));
        }

        var trimmed = notes.Trim();
        var combined = string.IsNullOrWhiteSpace(ResolutionNotes)
            ? trimmed
            : $"{ResolutionNotes}{Environment.NewLine}{trimmed}";

        if (combined.Length > MaxResolutionNotesLength)
        {
            throw new ArgumentException(
                $"Resolution notes cannot exceed {MaxResolutionNotesLength} characters.",
                nameof(notes));
        }

        ResolutionNotes = combined;
        Touch();
    }

    public void Close(Guid closedByAdminUserId, string? closingNotes, DateTime closedAtUtc)
    {
        if (Status != DisputeStatus.Open)
        {
            throw new DisputeClosureNotAllowedException(Id, Status);
        }

        if (closedByAdminUserId == Guid.Empty)
        {
            throw new ArgumentException("Admin user id is required.", nameof(closedByAdminUserId));
        }

        if (closedAtUtc == default || closedAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Closed timestamp must be UTC.", nameof(closedAtUtc));
        }

        if (!string.IsNullOrWhiteSpace(closingNotes))
        {
            AddResolutionNotes(closingNotes);
        }

        Status = DisputeStatus.Closed;
        ClosedAtUtc = closedAtUtc;
        ClosedByAdminUserId = closedByAdminUserId;
        Touch();

        RaiseDomainEvent(new DisputeClosedDomainEvent(
            Id,
            ReporterUserId,
            ReporterPartyType,
            RespondentUserId,
            RespondentPartyType,
            closedByAdminUserId,
            ResolutionNotes,
            closedAtUtc));
    }
}
