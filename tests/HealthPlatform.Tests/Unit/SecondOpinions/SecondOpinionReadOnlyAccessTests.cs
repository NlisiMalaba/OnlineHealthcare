using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords.ListHealthRecordEntries;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class SecondOpinionReadOnlyAccessTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Consulting_doctor_can_list_health_record_entries_while_second_opinion_is_pending()
    {
        var (healthRecordId, consultingDoctor, _) = await SeedPendingSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        var entries = await _host.Sender.Send(
            new ListHealthRecordEntriesQuery(healthRecordId),
            CancellationToken.None);

        Assert.NotNull(entries);
    }

    [Fact]
    public async Task Consulting_doctor_cannot_list_entries_after_second_opinion_is_completed()
    {
        var (healthRecordId, consultingDoctor, secondOpinionId) = await SeedPendingSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinionId,
                SecondOpinionResponseAction.Accept,
                "Recommend continued monitoring and follow-up in three months.",
                null),
            CancellationToken.None);

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => _host.Sender.Send(
            new ListHealthRecordEntriesQuery(healthRecordId),
            CancellationToken.None));

        Assert.Equal("ACCESS_DENIED", ex.Code);
    }

    [Fact]
    public async Task Consulting_doctor_cannot_list_entries_after_second_opinion_is_declined()
    {
        var (healthRecordId, consultingDoctor, secondOpinionId) = await SeedPendingSecondOpinionAsync();
        _host.CurrentUser.UserId = consultingDoctor.UserId;

        await _host.Sender.Send(
            new RespondToSecondOpinionCommand(
                secondOpinionId,
                SecondOpinionResponseAction.Decline,
                null,
                "Unable to review without recent imaging."),
            CancellationToken.None);

        var ex = await Assert.ThrowsAsync<AccessDeniedException>(() => _host.Sender.Send(
            new ListHealthRecordEntriesQuery(healthRecordId),
            CancellationToken.None));

        Assert.Equal("ACCESS_DENIED", ex.Code);
    }

    private async Task<(Guid HealthRecordId, Doctor ConsultingDoctor, Guid SecondOpinionId)> SeedPendingSecondOpinionAsync()
    {
        var patient = await SeedPatientAsync();
        var consultingDoctor = await SeedVerifiedDoctorAsync("read-only");
        _host.CurrentUser.UserId = patient.UserId;

        var result = await _host.Sender.Send(
            new RequestSecondOpinionCommand(
                consultingDoctor.Id,
                ["diagnoses", "lab_results"]),
            CancellationToken.None);

        var healthRecord = await _host.DbContext.HealthRecords.SingleAsync(x => x.PatientId == patient.Id);
        return (healthRecord.Id, consultingDoctor, result.Id);
    }

    private async Task<Doctor> SeedVerifiedDoctorAsync(string suffix)
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand($"doctor-{suffix}-{Guid.NewGuid():N}@example.com"),
            CancellationToken.None);
        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private async Task<Patient> SeedPatientAsync()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Read Only Access Patient",
                null,
                $"read-only-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstAsync();
    }
}
