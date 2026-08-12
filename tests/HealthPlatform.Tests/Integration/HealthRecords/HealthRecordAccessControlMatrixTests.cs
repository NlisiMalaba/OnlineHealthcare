using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.HealthRecords;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.VerifyDoctorLicense;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.HealthRecords;

/// <summary>
/// Cross-role health-record access matrix (patient, doctor, pharmacy, lab_partner, insurer, admin).
/// Handler-level outcomes: patient self-access, doctor grant-gated reads (P24), other roles lack
/// the required profile and cannot read clinical records.
/// </summary>
public sealed class HealthRecordAccessControlMatrixTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Theory]
    [InlineData(ApplicationRoles.Patient, true)]
    [InlineData(ApplicationRoles.Doctor, false)]
    [InlineData(ApplicationRoles.Pharmacy, false)]
    [InlineData(ApplicationRoles.LabPartner, false)]
    [InlineData(ApplicationRoles.Insurer, false)]
    [InlineData(ApplicationRoles.Admin, false)]
    public async Task Patient_self_health_record_endpoint_allows_only_patient_role(
        string role,
        bool shouldAllow)
    {
        var patientRegistration = await RegisterPatientAsync();
        var actorUserId = await ResolveActorUserIdAsync(role, patientRegistration);

        _host.CurrentUser.UserId = actorUserId;
        var controller = new PatientHealthRecordController(_host.Sender);

        if (shouldAllow)
        {
            var result = await controller.GetAsync(CancellationToken.None);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var record = Assert.IsType<PatientHealthRecordDto>(ok.Value);
            Assert.Equal(patientRegistration.HealthRecordId, record.HealthRecordId);
            return;
        }

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            async () => _ = await controller.GetAsync(CancellationToken.None));
        Assert.Equal(HealthRecordErrorCodes.PatientNotFound, exception.Code);
    }

    [Theory]
    [InlineData(ApplicationRoles.Patient, false, false)]
    [InlineData(ApplicationRoles.Doctor, true, true)]
    [InlineData(ApplicationRoles.Doctor, false, false)]
    [InlineData(ApplicationRoles.Pharmacy, false, false)]
    [InlineData(ApplicationRoles.LabPartner, false, false)]
    [InlineData(ApplicationRoles.Insurer, false, false)]
    [InlineData(ApplicationRoles.Admin, false, false)]
    public async Task Doctor_health_record_entries_endpoint_role_and_grant_matrix(
        string role,
        bool grantAccess,
        bool shouldAllow)
    {
        var patientRegistration = await RegisterPatientAsync();
        var doctorRegistration = await RegisterVerifiedDoctorAsync();
        var patientUserId = await GetPatientUserIdAsync(patientRegistration.PatientId);

        if (grantAccess)
        {
            _host.CurrentUser.UserId = patientUserId;
            var accessController = new PatientHealthRecordAccessController(_host.Sender);
            await accessController.GrantAsync(
                new GrantHealthRecordAccessRequest { DoctorId = doctorRegistration.DoctorId },
                CancellationToken.None);
        }

        var actorUserId = role == ApplicationRoles.Doctor
            ? doctorRegistration.DoctorUserId
            : await ResolveActorUserIdAsync(role, patientRegistration);

        _host.CurrentUser.UserId = actorUserId;
        var entriesController = new HealthRecordEntriesController(_host.Sender);

        if (shouldAllow)
        {
            var listResult = await entriesController.ListAsync(
                patientRegistration.HealthRecordId,
                CancellationToken.None);
            var ok = Assert.IsType<OkObjectResult>(listResult.Result);
            Assert.IsAssignableFrom<IReadOnlyList<HealthRecordEntryDto>>(ok.Value);
            return;
        }

        if (role == ApplicationRoles.Doctor)
        {
            await Assert.ThrowsAsync<AccessDeniedException>(async () =>
                _ = await entriesController.ListAsync(
                    patientRegistration.HealthRecordId,
                    CancellationToken.None));

            var auditLog = await _host.DbContext.AuditLogs
                .OrderByDescending(log => log.TimestampUtc)
                .FirstAsync(log => log.Action == AuditActions.HealthRecordAccessDenied);
            Assert.Equal(doctorRegistration.DoctorId, auditLog.ActorId);
            Assert.Equal(patientRegistration.HealthRecordId, auditLog.ResourceId);
            return;
        }

        var notFound = await Assert.ThrowsAsync<NotFoundException>(async () =>
            _ = await entriesController.ListAsync(
                patientRegistration.HealthRecordId,
                CancellationToken.None));
        Assert.Equal(HealthRecordErrorCodes.DoctorNotFound, notFound.Code);
    }

    [Fact]
    public async Task All_non_patient_roles_cannot_use_patient_self_endpoint_for_target_patient()
    {
        var patientRegistration = await RegisterPatientAsync();
        var roles = new[]
        {
            ApplicationRoles.Doctor,
            ApplicationRoles.Pharmacy,
            ApplicationRoles.LabPartner,
            ApplicationRoles.Insurer,
            ApplicationRoles.Admin
        };

        foreach (var role in roles)
        {
            _host.CurrentUser.UserId = await ResolveActorUserIdAsync(role, patientRegistration);
            var controller = new PatientHealthRecordController(_host.Sender);

            var exception = await Assert.ThrowsAsync<NotFoundException>(
                async () => _ = await controller.GetAsync(CancellationToken.None));
            Assert.Equal(HealthRecordErrorCodes.PatientNotFound, exception.Code);
        }
    }

    private async Task<Guid> ResolveActorUserIdAsync(
        string role,
        PatientRegistrationResponseDto patientRegistration) =>
        role switch
        {
            ApplicationRoles.Patient => await GetPatientUserIdAsync(patientRegistration.PatientId),
            ApplicationRoles.Doctor => (await RegisterVerifiedDoctorAsync()).DoctorUserId,
            ApplicationRoles.Pharmacy => await RegisterPharmacyUserIdAsync(),
            ApplicationRoles.LabPartner => await SeedLabPartnerUserIdAsync(),
            ApplicationRoles.Insurer => await SeedRoleOnlyUserAsync(ApplicationRoles.Insurer),
            ApplicationRoles.Admin => await SeedRoleOnlyUserAsync(ApplicationRoles.Admin),
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role.")
        };

    private async Task<PatientRegistrationResponseDto> RegisterPatientAsync() =>
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Matrix Access Patient",
                null,
                $"matrix-patient-{Guid.NewGuid():N}@example.com",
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

    private async Task<Guid> RegisterPharmacyUserIdAsync()
    {
        var registration = await _host.Sender.Send(
            PharmacyRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var pharmacy = await _host.DbContext.Pharmacies.SingleAsync(p => p.Id == registration.PharmacyId);
        return pharmacy.UserId;
    }

    private async Task<Guid> SeedLabPartnerUserIdAsync()
    {
        var userManager = _host.GetRequiredService<UserManager<ApplicationUser>>();
        var email = $"lab-partner-{Guid.NewGuid():N}@example.com";
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, PatientRegistrationTestHost.ValidPassword);
        Assert.True(createResult.Succeeded, string.Join(", ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.LabPartner);
        Assert.True(roleResult.Succeeded, string.Join(", ", roleResult.Errors.Select(e => e.Description)));

        var labPartner = LabPartner.Register(
            Guid.CreateVersion7(),
            user.Id,
            "Matrix Diagnostics",
            $"LAB-{Guid.NewGuid():N}"[..12],
            "1 Lab Street, Harare",
            new GeoPoint(-17.83, 31.05),
            email,
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}");

        await _host.GetRequiredService<ILabPartnerRepository>().AddAsync(labPartner, CancellationToken.None);
        return user.Id;
    }

    private async Task<Guid> SeedRoleOnlyUserAsync(string role)
    {
        var userManager = _host.GetRequiredService<UserManager<ApplicationUser>>();
        var email = $"{role}-{Guid.NewGuid():N}@example.com";
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, PatientRegistrationTestHost.ValidPassword);
        Assert.True(createResult.Succeeded, string.Join(", ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(user, role);
        Assert.True(roleResult.Succeeded, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
        return user.Id;
    }

    private async Task<Guid> GetPatientUserIdAsync(Guid patientId)
    {
        var patient = await _host.DbContext.Patients.SingleAsync(p => p.Id == patientId);
        return patient.UserId;
    }
}
