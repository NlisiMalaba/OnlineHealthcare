namespace HealthPlatform.Application.Identity.Erasure;

/// <summary>
/// Anonymizes ASP.NET Identity credentials for an erased patient (email, username, phone).
/// </summary>
public interface IPatientIdentityAnonymizer
{
    Task AnonymizeAsync(Guid userId, Guid patientId, CancellationToken ct);
}
