using System.Text.Json;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.EmergencyResponse.HandleIotCollapseDetection;
using HealthPlatform.Application.EmergencyResponse.ResolveEmergencyAlert;
using HealthPlatform.Application.EmergencyResponse.TriggerManualSos;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.NextOfKin.AddNextOfKinContact;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.NextOfKin;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.EmergencyResponse;

public sealed class EmergencyResponseScaffoldTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task TriggerManualSos_without_gps_still_notifies_next_of_kin_and_emergency_webhook()
    {
        var patient = await RegisterPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        await _host.Sender.Send(
            new AddNextOfKinContactCommand(
                "Emergency Contact",
                "Spouse",
                "+263771234567",
                null,
                false),
            CancellationToken.None);

        var result = await _host.Sender.Send(
            new TriggerManualSosCommand(Latitude: null, Longitude: null),
            CancellationToken.None);

        Assert.False(result.LocationAvailable);
        Assert.False(result.Alert.HasLocation);
        Assert.Null(result.Alert.Latitude);
        Assert.Null(result.Alert.Longitude);
        Assert.Equal(EmergencyAlertTriggerSource.ManualSos, result.Alert.TriggerSource);
        Assert.Equal(EmergencyAlertOverallStatus.Dispatched, result.Alert.OverallStatus);
        Assert.True(result.EmergencyServicesDispatchAttempted);

        Assert.Single(_host.EmergencyServicesDispatchClient.Calls);
        Assert.False(_host.EmergencyServicesDispatchClient.Calls[0].LocationAvailable);
        Assert.Single(_host.NextOfKinEmergencyAlertNotifier.Calls);

        var triggeredAudit = await _host.DbContext.AuditLogs
            .AsNoTracking()
            .SingleAsync(log => log.Action == AuditActions.EmergencySosTriggered && log.ResourceId == result.Alert.Id);

        using var doc = JsonDocument.Parse(triggeredAudit.MetadataJson!);
        Assert.False(doc.RootElement.GetProperty("location_available").GetBoolean());
    }

    [Fact]
    public async Task ResolveEmergencyAlert_writes_audit_log_with_resolution_fields()
    {
        var patient = await RegisterPatientAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var sos = await _host.Sender.Send(
            new TriggerManualSosCommand(-17.8252, 31.0335),
            CancellationToken.None);

        Assert.True(sos.LocationAvailable);

        var resolverId = Guid.CreateVersion7();
        var resolved = await _host.Sender.Send(
            new ResolveEmergencyAlertCommand(
                sos.Alert.Id,
                "Harare Ambulance Dispatch",
                "Patient stabilized on scene",
                resolverId),
            CancellationToken.None);

        Assert.True(resolved.IsResolved);
        Assert.Equal("Harare Ambulance Dispatch", resolved.RespondingParty);
        Assert.Equal("Patient stabilized on scene", resolved.Outcome);
        Assert.Equal(resolverId, resolved.ResolvedByActorId);
        Assert.NotNull(resolved.ResolvedAtUtc);

        var audit = await _host.DbContext.AuditLogs
            .AsNoTracking()
            .SingleAsync(log => log.Action == AuditActions.EmergencyAlertResolved && log.ResourceId == sos.Alert.Id);

        Assert.Equal(resolverId, audit.ActorId);
        Assert.Equal("emergency_alert", audit.ResourceType);

        using var doc = JsonDocument.Parse(audit.MetadataJson!);
        Assert.Equal(sos.Alert.Id, doc.RootElement.GetProperty("alert_id").GetGuid());
        Assert.Equal(patient.Id, doc.RootElement.GetProperty("patient_id").GetGuid());
        Assert.Equal("Harare Ambulance Dispatch", doc.RootElement.GetProperty("responding_party").GetString());
        Assert.Equal("Patient stabilized on scene", doc.RootElement.GetProperty("outcome").GetString());
        Assert.True(doc.RootElement.TryGetProperty("resolution_time_utc", out _));
    }

    [Fact]
    public async Task HandleIotCollapse_uses_same_emergency_alert_flow_as_manual_sos()
    {
        var patient = await RegisterPatientAsync();

        var result = await _host.Sender.Send(
            new HandleIotCollapseDetectionCommand(
                patient.Id,
                "Critical biometric collapse detected",
                "heart_rate",
                28,
                -17.8,
                31.0),
            CancellationToken.None);

        Assert.Equal(EmergencyAlertTriggerSource.IotCollapse, result.Alert.TriggerSource);
        Assert.Contains("heart_rate=28", result.Alert.TriggerReason, StringComparison.Ordinal);
        Assert.True(result.LocationAvailable);
        Assert.Single(_host.EmergencyServicesDispatchClient.Calls);
        Assert.Equal("IotCollapse", _host.EmergencyServicesDispatchClient.Calls[0].TriggerSource);
    }

    private async Task<Patient> RegisterPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "SOS Patient",
                null,
                $"sos-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
    }
}
