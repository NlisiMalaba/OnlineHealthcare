using FluentValidation.TestHelper;
using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Internal;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using HealthPlatform.Application.MentalHealth.CrisisProtocol.TriggerCrisisProtocolFromAiCallback;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.MentalHealth;

public sealed class InternalCrisisProtocolControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Trigger_endpoint_force_triggers_crisis_protocol()
    {
        var patient = await SeedPatientAsync();
        var controller = new InternalCrisisProtocolController(_host.Sender);

        var response = await controller.TriggerAsync(
            new TriggerCrisisProtocolFromAiCallbackRequest
            {
                PatientId = patient.Id,
                Source = "ai_assistant",
                MatchedKeywords = ["suicide"]
            },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        var crisis = Assert.IsType<CrisisProtocolDto>(payload.Value);
        Assert.True(crisis.Triggered);
        Assert.NotEmpty(crisis.Helplines);
    }

    [Fact]
    public void Validator_requires_matched_keywords()
    {
        var validator = new TriggerCrisisProtocolFromAiCallbackCommandValidator();
        var result = validator.TestValidate(
            new TriggerCrisisProtocolFromAiCallbackCommand(Guid.CreateVersion7(), "mood_log", []));
        result.ShouldHaveValidationErrorFor(command => command.MatchedKeywords);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Internal Crisis Patient",
                null,
                $"internal-crisis-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
