using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using HealthPlatform.Domain.HealthRecords;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class RequestSecondOpinionCommandHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Request_second_opinion_grants_section_access_and_notifies_doctor()
    {
        var patient = await SeedPatientAsync();
        var consultingDoctor = await SeedVerifiedDoctorAsync("consulting");
        _host.CurrentUser.UserId = patient.UserId;

        var result = await _host.Sender.Send(
            new RequestSecondOpinionCommand(
                consultingDoctor.Id,
                ["diagnoses", "lab_results", "medications"]),
            CancellationToken.None);

        Assert.Equal(patient.Id, result.PatientId);
        Assert.Equal(consultingDoctor.Id, result.ConsultingDoctorId);
        Assert.Equal("pending", result.Status);
        Assert.Equal(3, result.SharedSections.Count);
        Assert.NotNull(result.AccessGrantedAtUtc);

        Assert.Single(_host.SecondOpinionRequestedNotifier.Calls);
        var notification = _host.SecondOpinionRequestedNotifier.Calls[0];
        Assert.Equal(patient.UserId, notification.PatientUserId);
        Assert.Equal(consultingDoctor.UserId, notification.ConsultingDoctorUserId);
        Assert.Equal(result.Id, notification.SecondOpinionId);

        var stored = await _host.DbContext.SecondOpinions.SingleAsync(x => x.Id == result.Id);
        Assert.Equal(patient.Id, stored.PatientId);

        var healthRecord = await _host.DbContext.HealthRecords.SingleAsync(x => x.PatientId == patient.Id);
        var accessGrant = await _host.DbContext.HealthRecordAccesses.SingleAsync(
            x => x.HealthRecordId == healthRecord.Id && x.GrantedToDoctorId == consultingDoctor.Id);
        Assert.Equal(HealthRecordAccessType.Sections, accessGrant.AccessType);
        Assert.Equal(3, accessGrant.Sections.Count);
        Assert.Null(accessGrant.RevokedAtUtc);
    }

    [Fact]
    public async Task Request_second_opinion_rejects_duplicate_pending_request()
    {
        var patient = await SeedPatientAsync("duplicate");
        var consultingDoctor = await SeedVerifiedDoctorAsync("duplicate-consulting");
        _host.CurrentUser.UserId = patient.UserId;

        await _host.Sender.Send(
            new RequestSecondOpinionCommand(consultingDoctor.Id, ["diagnoses"]),
            CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(async () =>
            _ = await _host.Sender.Send(
                new RequestSecondOpinionCommand(consultingDoctor.Id, ["lab_results"]),
                CancellationToken.None));
    }

    [Fact]
    public async Task Request_second_opinion_rejects_unverified_doctor()
    {
        var patient = await SeedPatientAsync("unverified");
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var doctor = await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
        _host.CurrentUser.UserId = patient.UserId;

        var ex = await Assert.ThrowsAsync<DomainException>(async () =>
            _ = await _host.Sender.Send(
                new RequestSecondOpinionCommand(doctor.Id, ["diagnoses"]),
                CancellationToken.None));

        Assert.Equal("DOCTOR_NOT_VERIFIED", ex.Code);
    }

    private async Task<Doctor> SeedVerifiedDoctorAsync(string suffix)
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand($"doctor-{suffix}-{Guid.NewGuid():N}@example.com"),
            CancellationToken.None);
        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);
        return await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
    }

    private async Task<Patient> SeedPatientAsync(string suffix = "second-opinion")
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Second Opinion Patient",
                null,
                $"patient-{suffix}-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        return await _host.DbContext.Patients
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstAsync();
    }
}
