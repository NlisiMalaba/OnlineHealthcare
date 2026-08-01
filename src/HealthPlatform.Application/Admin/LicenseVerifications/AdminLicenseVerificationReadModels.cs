namespace HealthPlatform.Application.Admin.LicenseVerifications;

public sealed record PendingLicenseVerificationReadModel(
    Guid QueueItemId,
    Guid DoctorId,
    Guid UserId,
    string FullName,
    string LicenseNumber,
    string Specialty,
    int YearsOfExperience,
    string Email,
    string PhoneNumber,
    string ClinicAddress,
    string? CredentialsStorageKey,
    string VerificationStatus,
    DateTime QueuedAtUtc,
    DateTime DoctorRegisteredAtUtc);
