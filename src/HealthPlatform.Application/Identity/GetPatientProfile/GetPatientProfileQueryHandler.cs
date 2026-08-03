using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity.UpdatePatientProfile;
using HealthPlatform.Application.Storage;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.Identity.GetPatientProfile;

public sealed class GetPatientProfileQueryHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IStorageService storageService)
    : IRequestHandler<GetPatientProfileQuery, PatientProfileDto>
{
    public async Task<PatientProfileDto> Handle(GetPatientProfileQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        var patient = await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        string? photoUrl = null;
        if (!string.IsNullOrWhiteSpace(patient.ProfilePhotoStorageKey))
        {
            photoUrl = await storageService.GetSignedReadUrlAsync(patient.ProfilePhotoStorageKey, ct);
        }

        return new PatientProfileDto(
            patient.Id,
            patient.FullName,
            patient.DateOfBirth,
            patient.BloodType,
            patient.KnownAllergies,
            patient.ChronicConditions,
            photoUrl,
            patient.UpdatedAtUtc);
    }
}
