using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Queue.Manage;

public sealed record ListDoctorQueueQuery : IQuery<IReadOnlyList<QueueEntryDto>>;
