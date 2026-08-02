using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.RunSymptomCheck;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Search;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class RunSymptomCheckCommandHandlerTests
{
    [Fact]
    public async Task Handle_calls_ai_searches_doctors_and_logs_interaction()
    {
        var userId = Guid.CreateVersion7();
        var patient = Patient.RegisterWithEmail(userId, "Test Patient", "ai-handler@example.com");
        var doctorId = Guid.CreateVersion7();

        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(accessor => accessor.UserId).Returns(userId);

        var patientRepository = new Mock<IPatientRepository>();
        patientRepository
            .Setup(repository => repository.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        var aiClient = new Mock<IAiServiceClient>();
        aiClient
            .Setup(client => client.AnalyzeSymptomsAsync(It.IsAny<AiSymptomCheckRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiSymptomCheckResponse(
                [new PossibleConditionDto("chest_pain_cardiac", "Possible cardiac-related chest pain", 0.82)],
                [new RecommendedSpecialistDto("Cardiology", "Chest-related symptoms may need evaluation by a cardiologist.")],
                "Informational only.",
                "en"));

        var searchService = new Mock<ISearchService>();
        searchService
            .Setup(service => service.SearchDoctorsAsync(It.IsAny<DoctorSearchCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DoctorSearchPageDto(
                [
                    new DoctorSearchMatchDto(
                        doctorId,
                        "Dr Cardio",
                        "Cardiology",
                        4.8m,
                        12,
                        50m,
                        80m,
                        null)
                ],
                1));

        var logs = new Mock<IAiInteractionLogRepository>();
        logs
            .Setup(repository => repository.AddAsync(It.IsAny<AiInteractionLogCreateModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiInteractionLogCreateModel entry, CancellationToken _) =>
                new AiInteractionLogDto(
                    "log-1",
                    entry.PatientId,
                    entry.InteractionType,
                    entry.InputModality,
                    entry.Language,
                    entry.Symptoms,
                    entry.SymptomText,
                    entry.VoiceTranscript,
                    entry.PossibleConditions,
                    entry.RecommendedSpecialists,
                    entry.RecommendedDoctorIds,
                    entry.Disclaimer,
                    entry.CreatedAtUtc));

        var time = new FakeTimeProvider(DateTime.Parse("2026-08-01T12:00:00Z").ToUniversalTime());
        var handler = new RunSymptomCheckCommandHandler(
            currentUser.Object,
            patientRepository.Object,
            aiClient.Object,
            searchService.Object,
            logs.Object,
            time,
            NullLogger<RunSymptomCheckCommandHandler>.Instance);

        var result = await handler.Handle(
            new RunSymptomCheckCommand(["chest pain"], null, null, AiInputModality.Text, "en"),
            CancellationToken.None);

        Assert.Equal("log-1", result.InteractionId);
        Assert.Equal("Cardiology", result.RecommendedSpecialists[0].Specialty);
        Assert.Single(result.RecommendedDoctors);
        Assert.Equal(doctorId, result.RecommendedDoctors[0].DoctorId);

        logs.Verify(
            repository => repository.AddAsync(
                It.Is<AiInteractionLogCreateModel>(entry =>
                    entry.PatientId == patient.Id &&
                    entry.RecommendedDoctorIds.Contains(doctorId)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_throws_when_patient_missing()
    {
        var currentUser = new Mock<ICurrentUserAccessor>();
        currentUser.SetupGet(accessor => accessor.UserId).Returns(Guid.CreateVersion7());

        var patientRepository = new Mock<IPatientRepository>();
        patientRepository
            .Setup(repository => repository.GetByUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Patient?)null);

        var handler = new RunSymptomCheckCommandHandler(
            currentUser.Object,
            patientRepository.Object,
            Mock.Of<IAiServiceClient>(),
            Mock.Of<ISearchService>(),
            Mock.Of<IAiInteractionLogRepository>(),
            new FakeTimeProvider(DateTime.UtcNow),
            NullLogger<RunSymptomCheckCommandHandler>.Instance);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(
                new RunSymptomCheckCommand(["fever"], null, null, AiInputModality.Text, "en"),
                CancellationToken.None));
    }
}
