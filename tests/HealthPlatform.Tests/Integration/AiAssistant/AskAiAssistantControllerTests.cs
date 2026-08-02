using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.AiAssistant;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.AiAssistant;

public sealed class AskAiAssistantControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Ask_clinical_question_returns_informational_disclaimer()
    {
        var patient = await SeedPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var controller = new AiAssistantController(_host.Sender);
        var response = await controller.AskAsync(
            new AskAiAssistantRequest
            {
                Question = "What dosage should I take for this pain?",
                Language = "en"
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var result = Assert.IsType<AskAiAssistantResultDto>(payload.Value);
        Assert.True(result.RequiresClinicalJudgment);
        Assert.True(result.ConsultDoctorRecommended);
        Assert.False(string.IsNullOrWhiteSpace(result.Disclaimer));
        Assert.Contains("doctor", result.Disclaimer, StringComparison.OrdinalIgnoreCase);
        Assert.False(string.IsNullOrWhiteSpace(result.InteractionId));
    }

    [Fact]
    public async Task Ask_platform_question_omits_clinical_disclaimer()
    {
        var patient = await SeedPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var controller = new AiAssistantController(_host.Sender);
        var response = await controller.AskAsync(
            new AskAiAssistantRequest
            {
                Question = "How do I book an appointment?",
                Language = "en"
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var result = Assert.IsType<AskAiAssistantResultDto>(payload.Value);
        Assert.False(result.RequiresClinicalJudgment);
        Assert.Null(result.Disclaimer);
        Assert.False(result.ConsultDoctorRecommended);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Ask Patient",
                null,
                $"ask-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
