using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.Appointments.AvailabilitySlots;

public sealed class ListPublicDoctorAvailabilitySlotsQueryHandler(
    IDoctorRepository doctorRepository)
    : IRequestHandler<ListPublicDoctorAvailabilitySlotsQuery, IReadOnlyList<DoctorAvailabilitySlotDto>>
{
    public async Task<IReadOnlyList<DoctorAvailabilitySlotDto>> Handle(
        ListPublicDoctorAvailabilitySlotsQuery request,
        CancellationToken ct)
    {
        var doctor = await doctorRepository.GetByIdWithSlotsAsync(request.DoctorId, ct)
            ?? throw new NotFoundException(
                AppointmentErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");

        if (doctor.VerificationStatus != DoctorVerificationStatus.Verified)
        {
            throw new NotFoundException(
                AppointmentErrorCodes.DoctorNotFound,
                "Doctor is not available for booking.");
        }

        return doctor.AvailabilitySlots
            .Where(slot => slot.IsActive)
            .OrderBy(slot => slot.DayOfWeek)
            .ThenBy(slot => slot.StartTime)
            .Select(slot => slot.ToDto())
            .ToList();
    }
}
