using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.MentalHealth;
using HealthPlatform.Domain.Identity;
using MediatR;

namespace HealthPlatform.Application.HealthRecords.GetPatientHealthRecordForDoctor;

public sealed class GetPatientHealthRecordForDoctorQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IPatientRepository patientRepository,
    IHealthRecordRepository healthRecordRepository,
    IHealthRecordEntryRepository healthRecordEntryRepository,
    IHealthRecordAccessGuard healthRecordAccessGuard)
    : IRequestHandler<GetPatientHealthRecordForDoctorQuery, PatientHealthRecordDto>
{
    public async Task<PatientHealthRecordDto> Handle(
        GetPatientHealthRecordForDoctorQuery request,
        CancellationToken ct)
    {
        var doctor = await ResolveVerifiedDoctorAsync(ct);

        _ = await patientRepository.GetByIdAsync(request.PatientId, ct)
            ?? throw new NotFoundException(
                HealthRecordErrorCodes.PatientNotFound,
                "Patient profile was not found.");

        var healthRecord = await healthRecordRepository.GetByPatientIdAsync(request.PatientId, ct)
            ?? throw new NotFoundException(
                HealthRecordErrorCodes.HealthRecordNotFound,
                "Health record was not found.");

        await healthRecordAccessGuard.EnsureDoctorCanReadAsync(
            healthRecord.Id,
            doctor.Id,
            HealthRecordAccessOperations.GetRecord,
            ct);

        var entries = await healthRecordEntryRepository.ListByHealthRecordIdAsync(
            healthRecord.Id,
            patientVisibleOnly: false,
            ct);

        var visibleEntries = TherapySessionEntryAccessRules.FilterForDoctor(entries, doctor.Id);

        return new PatientHealthRecordDto(
            healthRecord.Id,
            healthRecord.PatientId,
            healthRecord.CreatedAtUtc,
            visibleEntries);
    }

    private async Task<Doctor> ResolveVerifiedDoctorAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        var doctor = await doctorRepository.GetByUserIdWithSlotsAsync(userId, ct)
            ?? throw new NotFoundException(
                HealthRecordErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");

        if (doctor.VerificationStatus != DoctorVerificationStatus.Verified)
        {
            throw new DomainException(
                HealthRecordErrorCodes.DoctorNotVerified,
                "Only verified doctors can access patient health records.");
        }

        return doctor;
    }
}
