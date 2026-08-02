using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using HealthPlatform.Domain.MentalHealth;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class AiCrisisKeywordDetectorTests
{
    [Fact]
    public async Task Returns_true_when_ai_detects_keywords()
    {
        var ai = new Mock<IAiServiceClient>();
        ai.Setup(client => client.DetectEmergencyKeywordsAsync(
                It.IsAny<AiEmergencyKeywordDetectionRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiEmergencyKeywordDetectionResponse(
                true,
                ["suicide"],
                true,
                "prompt",
                [],
                false));

        var detector = new AiCrisisKeywordDetector(ai.Object, NullLogger<AiCrisisKeywordDetector>.Instance);
        Assert.True(await detector.ContainsCrisisKeywordAsync("I feel suicidal", CancellationToken.None));
    }

    [Fact]
    public async Task Falls_back_to_local_policies_when_ai_throws()
    {
        var ai = new Mock<IAiServiceClient>();
        ai.Setup(client => client.DetectEmergencyKeywordsAsync(
                It.IsAny<AiEmergencyKeywordDetectionRequest>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("AI down"));

        var detector = new AiCrisisKeywordDetector(ai.Object, NullLogger<AiCrisisKeywordDetector>.Instance);
        Assert.True(await detector.ContainsCrisisKeywordAsync("I want to end my life", CancellationToken.None));
        Assert.False(await detector.ContainsCrisisKeywordAsync("I had a stressful day", CancellationToken.None));
        Assert.True(CrisisKeywordPolicies.ContainsCrisisKeyword("I want to end my life"));
    }
}
