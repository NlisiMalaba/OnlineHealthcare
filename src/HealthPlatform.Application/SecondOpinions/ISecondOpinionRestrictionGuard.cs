namespace HealthPlatform.Application.SecondOpinions;

public interface ISecondOpinionRestrictionGuard
{
    Task EnsureDoctorNotRestrictedAsync(
        Guid doctorId,
        Guid patientId,
        string operation,
        CancellationToken ct);

    Task EnsureDoctorNotRestrictedForHealthRecordAsync(
        Guid doctorId,
        Guid healthRecordId,
        string operation,
        CancellationToken ct);
}
