namespace HealthPlatform.Application.Admin.LicenseVerifications;

public sealed record PendingLicenseVerificationDto(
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

public sealed record PendingLicenseVerificationListDto(
    IReadOnlyList<PendingLicenseVerificationDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
