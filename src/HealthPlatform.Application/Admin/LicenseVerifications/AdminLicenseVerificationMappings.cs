namespace HealthPlatform.Application.Admin.LicenseVerifications;

internal static class AdminLicenseVerificationMappings
{
    public static PendingLicenseVerificationDto ToDto(this PendingLicenseVerificationReadModel item) =>
        new(
            item.QueueItemId,
            item.DoctorId,
            item.UserId,
            item.FullName,
            item.LicenseNumber,
            item.Specialty,
            item.YearsOfExperience,
            item.Email,
            item.PhoneNumber,
            item.ClinicAddress,
            item.CredentialsStorageKey,
            item.VerificationStatus,
            item.QueuedAtUtc,
            item.DoctorRegisteredAtUtc);
}
