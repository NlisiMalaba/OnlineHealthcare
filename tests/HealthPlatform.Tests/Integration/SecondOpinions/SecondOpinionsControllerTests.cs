using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.SecondOpinions;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Domain.HealthRecords;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.SecondOpinions;

public sealed class SecondOpinionsControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task RequestAsync_grants_read_only_section_access_and_notifies_doctor()
    {
        var patientRegistration = await RegisterPatientAsync();
        var doctorRegistration = await RegisterVerifiedDoctorAsync();
        var patientUserId = await GetPatientUserIdAsync(patientRegistration.PatientId);

        _host.CurrentUser.UserId = patientUserId;
        var controller = new SecondOpinionsController(_host.Sender);
        var result = await controller.RequestAsync(
            new RequestSecondOpinionRequest
            {
                ConsultingDoctorId = doctorRegistration.DoctorId,
                SharedSections = ["diagnoses", "medications"]
            },
            CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result.Result);
        var dto = Assert.IsAssignableFrom<Application.SecondOpinions.SecondOpinionDto>(created.Value);
        Assert.Equal("pending", dto.Status);
        Assert.Equal(2, dto.SharedSections.Count);

        _host.CurrentUser.UserId = doctorRegistration.DoctorUserId;
        var entriesController = new HealthRecordEntriesController(_host.Sender);
        var listResult = await entriesController.ListAsync(patientRegistration.HealthRecordId, CancellationToken.None);
        var ok = Assert.IsType<OkObjectResult>(listResult.Result);
        Assert.IsAssignableFrom<IReadOnlyList<HealthRecordEntryDto>>(ok.Value);

        var auditLog = await _host.DbContext.AuditLogs.SingleAsync(
            x => x.Action == AuditActions.HealthRecordAccessGranted);
        Assert.Equal(patientRegistration.PatientId, auditLog.ActorId);

        var accessGrant = await _host.DbContext.HealthRecordAccesses.SingleAsync(
            x => x.HealthRecordId == patientRegistration.HealthRecordId
                && x.GrantedToDoctorId == doctorRegistration.DoctorId);
        Assert.Equal(HealthRecordAccessType.Sections, accessGrant.AccessType);
    }

    [Fact]
    public async Task RespondAsync_accept_attaches_clinical_notes_and_notifies_patient()
    {
        var patientRegistration = await RegisterPatientAsync();
        var doctorRegistration = await RegisterVerifiedDoctorAsync();
        var patientUserId = await GetPatientUserIdAsync(patientRegistration.PatientId);

        _host.CurrentUser.UserId = patientUserId;
        var controller = new SecondOpinionsController(_host.Sender);
        var requestResult = await controller.RequestAsync(
            new RequestSecondOpinionRequest
            {
                ConsultingDoctorId = doctorRegistration.DoctorId,
                SharedSections = ["diagnoses"]
            },
            CancellationToken.None);
        var created = Assert.IsType<CreatedResult>(requestResult.Result);
        var requested = Assert.IsAssignableFrom<Application.SecondOpinions.SecondOpinionDto>(created.Value);

        _host.CurrentUser.UserId = doctorRegistration.DoctorUserId;
        const string clinicalNotes = "Continue current treatment and schedule follow-up in three months.";
        var respondResult = await controller.RespondAsync(
            requested.Id,
            new RespondToSecondOpinionRequest
            {
                Action = SecondOpinionResponseAction.Accept,
                ClinicalNotes = clinicalNotes
            },
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(respondResult.Result);
        var responded = Assert.IsAssignableFrom<Application.SecondOpinions.SecondOpinionDto>(ok.Value);
        Assert.Equal("completed", responded.Status);
        Assert.Equal(clinicalNotes, responded.ClinicalNotes);
        Assert.NotNull(responded.ResponseEntryId);

        Assert.Single(_host.HealthRecordEntryRepository.SecondOpinionResponses);
        Assert.Equal(clinicalNotes, _host.HealthRecordEntryRepository.SecondOpinionResponses[0].ClinicalNotes);
        Assert.Single(_host.SecondOpinionRespondedNotifier.Calls);
    }

    private async Task<PatientRegistrationResponseDto> RegisterPatientAsync() =>
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Second Opinion Patient",
                null,
                $"second-opinion-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

    private async Task<(Guid DoctorId, Guid DoctorUserId)> RegisterVerifiedDoctorAsync()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        await _host.Sender.Send(new VerifyDoctorLicenseCommand(registration.DoctorId), CancellationToken.None);

        var doctor = await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
        return (doctor.Id, doctor.UserId);
    }

    private async Task<Guid> GetPatientUserIdAsync(Guid patientId)
    {
        var patient = await _host.DbContext.Patients.SingleAsync(p => p.Id == patientId);
        return patient.UserId;
    }
}
