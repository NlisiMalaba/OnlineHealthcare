namespace HealthPlatform.Application.MentalHealth.CrisisProtocol;

public interface ICrisisKeywordDetector
{
    Task<bool> ContainsCrisisKeywordAsync(string? input, CancellationToken ct);
}
