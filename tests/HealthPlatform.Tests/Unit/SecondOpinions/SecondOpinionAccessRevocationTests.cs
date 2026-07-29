using HealthPlatform.Domain.SecondOpinions;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class SecondOpinionAccessRevocationTests
{
    [Fact]
    public void RevokeAccess_sets_timestamp_only_after_terminal_status()
    {
        var secondOpinion = SecondOpinion.Request(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ["diagnoses"],
            DateTime.UtcNow);

        secondOpinion.Decline("Schedule conflict", DateTime.UtcNow);
        var revokedAtUtc = DateTime.UtcNow.AddMinutes(1);

        secondOpinion.RevokeAccess(revokedAtUtc);

        Assert.Equal(revokedAtUtc, secondOpinion.AccessRevokedAtUtc);
    }

    [Fact]
    public void RevokeAccess_is_idempotent()
    {
        var secondOpinion = SecondOpinion.Request(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ["diagnoses"],
            DateTime.UtcNow);

        secondOpinion.Decline("Unavailable", DateTime.UtcNow);
        var firstRevokedAtUtc = DateTime.UtcNow.AddMinutes(1);
        var secondRevokedAtUtc = DateTime.UtcNow.AddMinutes(2);

        secondOpinion.RevokeAccess(firstRevokedAtUtc);
        secondOpinion.RevokeAccess(secondRevokedAtUtc);

        Assert.Equal(firstRevokedAtUtc, secondOpinion.AccessRevokedAtUtc);
    }

    [Fact]
    public void RevokeAccess_rejects_pending_second_opinion()
    {
        var secondOpinion = SecondOpinion.Request(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ["diagnoses"],
            DateTime.UtcNow);

        Assert.Throws<InvalidOperationException>(() => secondOpinion.RevokeAccess(DateTime.UtcNow));
    }
}
