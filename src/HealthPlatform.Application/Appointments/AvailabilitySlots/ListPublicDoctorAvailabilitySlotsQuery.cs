using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Appointments.AvailabilitySlots;

public sealed record ListPublicDoctorAvailabilitySlotsQuery(Guid DoctorId)
    : IQuery<IReadOnlyList<DoctorAvailabilitySlotDto>>;
