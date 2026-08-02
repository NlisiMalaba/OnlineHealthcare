using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.AiAssistant;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Search;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.AiAssistant;

public sealed class AiAssistantControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Symptom_check_returns_conditions_and_persists_interaction()
    {
        var patient = await SeedPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var doctorId = Guid.CreateVersion7();
        _host.SearchService.SeedDoctorSearchResults(
        [
            new DoctorSearchMatchDto(
                doctorId,
                "Dr General",
                "General Practice",
                4.5m,
                10,
                40m,
                60m,
                null)
        ]);

        var controller = new AiAssistantController(_host.Sender);
        var response = await controller.RunSymptomCheckAsync(
            new RunSymptomCheckRequest
            {
                Symptoms = ["fever", "cough"],
                InputModality = "text",
                Language = "en"
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var result = Assert.IsType<SymptomCheckResultDto>(payload.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.InteractionId));
        Assert.NotEmpty(result.PossibleConditions);
        Assert.NotEmpty(result.RecommendedSpecialists);
        Assert.Contains(result.RecommendedDoctors, doctor => doctor.DoctorId == doctorId);
        Assert.Equal("en", result.Language);
        Assert.False(result.CrisisProtocol.Triggered);

        var listResponse = await controller.ListInteractionsAsync(null, null, CancellationToken.None);
        var listPayload = Assert.IsType<OkObjectResult>(listResponse.Result);
        var logs = Assert.IsAssignableFrom<IReadOnlyList<AiInteractionLogDto>>(listPayload.Value);
        Assert.Single(logs);
        Assert.Equal(result.InteractionId, logs[0].Id);
        Assert.Equal(patient.Id, logs[0].PatientId);
    }

    [Fact]
    public async Task Symptom_check_with_french_language_returns_localized_disclaimer()
    {
        var patient = await SeedPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var controller = new AiAssistantController(_host.Sender);
        var response = await controller.RunSymptomCheckAsync(
            new RunSymptomCheckRequest
            {
                Symptoms = ["headache"],
                Language = "fr"
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var result = Assert.IsType<SymptomCheckResultDto>(payload.Value);
        Assert.Equal("fr", result.Language);
        Assert.Contains("éducatif", result.Disclaimer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Symptom_check_with_crisis_keywords_returns_triggered_protocol()
    {
        var patient = await SeedPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var controller = new AiAssistantController(_host.Sender);
        var response = await controller.RunSymptomCheckAsync(
            new RunSymptomCheckRequest
            {
                Symptoms = ["I want to end my life"],
                Language = "en"
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var result = Assert.IsType<SymptomCheckResultDto>(payload.Value);
        Assert.True(result.CrisisProtocol.Triggered);
        Assert.NotEmpty(result.CrisisProtocol.Helplines);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "AI Patient",
                null,
                $"ai-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
