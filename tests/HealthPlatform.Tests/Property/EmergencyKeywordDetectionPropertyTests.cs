using FsCheck.Xunit;
using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.MentalHealth;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.MentalHealth;
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Properties;

public sealed class EmergencyKeywordDetectionPropertyTests
{
    // Feature: online-healthcare-platform, Property 26: Emergency Keyword Detection
    [Property(Arbitrary = [typeof(CrisisKeywordArbitraries)], MaxTest = 100)]
    public bool Crisis_keywords_in_mood_log_or_ai_input_trigger_protocol_with_emergency_options(
        EmergencyKeywordDetectionCase input) =>
        RunEmergencyKeywordDetectionInvariantAsync(input).GetAwaiter().GetResult();

    private static async Task<bool> RunEmergencyKeywordDetectionInvariantAsync(
        EmergencyKeywordDetectionCase input)
    {
        var containsKeyword = CrisisKeywordPolicies.ContainsCrisisKeyword(input.InputText);
        if (containsKeyword != input.ContainsCrisisKeyword)
        {
            return false;
        }

        await using var host = new PatientRegistrationTestHost();
        var patient = await SeedPatientAsync(host);
        host.CurrentUser.UserId = patient.UserId;

        var protocol = input.Channel == CrisisInputChannel.MoodLog
            ? await EvaluateViaMoodLogAsync(host, input.InputText)
            : await EvaluateViaAiAssistantAsync(host, input.InputText);

        if (input.ContainsCrisisKeyword)
        {
            return protocol.Triggered
                && !string.IsNullOrWhiteSpace(protocol.EmergencyServicesPrompt)
                && protocol.Helplines.Count > 0;
        }

        return !protocol.Triggered && protocol.Helplines.Count == 0;
    }

    private static async Task<CrisisProtocolDto> EvaluateViaMoodLogAsync(
        PatientRegistrationTestHost host,
        string notes)
    {
        var controller = new MoodLogsController(host.Sender);
        var created = await controller.CreateAsync(
            new CreateMoodLogRequest { Rating = 2, Notes = notes },
            CancellationToken.None);

        var createdResult = Assert.IsType<CreatedResult>(created.Result);
        var payload = Assert.IsType<Application.MentalHealth.MoodLogs.MoodLogMutationResultDto>(
            createdResult.Value);
        return payload.CrisisProtocol;
    }

    private static async Task<CrisisProtocolDto> EvaluateViaAiAssistantAsync(
        PatientRegistrationTestHost host,
        string inputText)
    {
        var controller = new CrisisProtocolController(host.Sender);
        var response = await controller.EvaluateAsync(
            new EvaluateCrisisInputRequest { InputText = inputText },
            CancellationToken.None);

        var payload = Assert.IsType<OkObjectResult>(response.Result);
        return Assert.IsType<CrisisProtocolDto>(payload.Value);
    }

    private static async Task<Patient> SeedPatientAsync(PatientRegistrationTestHost host)
    {
        await host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "P26 Patient",
                null,
                $"p26-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
