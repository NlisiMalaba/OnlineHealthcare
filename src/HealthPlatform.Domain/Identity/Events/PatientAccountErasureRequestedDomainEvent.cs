using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Identity.Events;

/// <summary>
/// Raised when a patient account is soft-deleted and PII anonymized (GDPR right to erasure).
/// Does not carry plaintext PII — only opaque identifiers and optional storage cleanup key.
/// </summary>
public sealed record PatientAccountErasureRequestedDomainEvent(
    Guid PatientId,
    Guid UserId,
    DateTime ErasedAtUtc,
    string? ProfilePhotoStorageKey) : DomainEvent;
