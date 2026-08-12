using MediatR;

namespace HealthPlatform.Application.Identity.Notifications;

public sealed record PatientAccountErasureRequestedNotification(
    Guid PatientId,
    Guid UserId,
    DateTime ErasedAtUtc,
    string? ProfilePhotoStorageKey,
    DateTime OccurredAtUtc) : INotification;
