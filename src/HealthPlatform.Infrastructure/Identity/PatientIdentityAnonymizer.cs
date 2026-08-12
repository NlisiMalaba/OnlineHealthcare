using HealthPlatform.Application.Identity.Erasure;
using HealthPlatform.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Identity;

public sealed class PatientIdentityAnonymizer(
    UserManager<ApplicationUser> userManager,
    ILogger<PatientIdentityAnonymizer> logger) : IPatientIdentityAnonymizer
{
    public async Task AnonymizeAsync(Guid userId, Guid patientId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new InvalidOperationException($"User '{userId}' was not found.");

        var anonymizedEmail = $"erased-{patientId:N}@erased.invalid";
        var anonymizedUserName = $"erased-{patientId:N}";

        user.Email = anonymizedEmail;
        user.NormalizedEmail = userManager.NormalizeEmail(anonymizedEmail);
        user.UserName = anonymizedUserName;
        user.NormalizedUserName = userManager.NormalizeName(anonymizedUserName);
        user.PhoneNumber = null;
        user.EmailConfirmed = false;
        user.PhoneNumberConfirmed = false;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to anonymize identity user '{userId}': {errors}");
        }

        logger.LogInformation(
            "Anonymized identity credentials for erased patient {PatientId}.",
            patientId);
    }
}
