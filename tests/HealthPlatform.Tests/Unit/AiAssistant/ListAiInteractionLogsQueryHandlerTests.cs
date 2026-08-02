using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class ListAiInteractionLogsQueryHandlerTests
{
    [Fact]
    public async Task Handle_returns_patient_scoped_logs()
    {
        var userId = Guid.CreateVersion7();
        var patient = Patient.RegisterWithEmail(userId, "List Patient", "ai-list@example.com");

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(accessor => accessor.UserId).Returns(userId);

        var patientRepository = new Mock<IPatientRepository>();
        patientRepository
            .Setup(repository => repository.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        var expected = new List<AiInteractionLogDto>
        {
            new(
                "log-1",
                patient.Id,
                AiAssistantPolicies.InteractionTypeSymptomCheck,
                "text",
                "en",
                ["fever"],
                null,
                null,
                [],
                [],
                [],
                "disclaimer",
                DateTime.UtcNow)
        };

        var logs = new Mock<IAiInteractionLogRepository>();
        logs
            .Setup(repository => repository.ListByPatientIdAsync(
                patient.Id,
                null,
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var handler = new ListAiInteractionLogsQueryHandler(
            currentUser.Object,
            patientRepository.Object,
            logs.Object);

        var result = await handler.Handle(new ListAiInteractionLogsQuery(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("log-1", result[0].Id);
    }
}
