using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;

namespace HealthPlatform.Application.DoctorDashboard;

internal static class DoctorDashboardActorResolver
{
    public static async Task<Doctor> ResolveCurrentDoctorAsync(
        ICurrentUserAccessor currentUser,
        IDoctorRepository doctorRepository,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await doctorRepository.GetByUserIdWithSlotsAsync(userId, ct)
            ?? throw new NotFoundException("DOCTOR_NOT_FOUND", "Doctor profile was not found.");
    }
}
