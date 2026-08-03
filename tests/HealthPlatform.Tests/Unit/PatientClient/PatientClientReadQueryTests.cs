using HealthPlatform.Application.Appointments.AvailabilitySlots;
using HealthPlatform.Application.Appointments.ListPatientAppointments;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Prescriptions.ListPatientPrescriptions;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.EmergencyResponse;

// Reuse host; patient list endpoints for Flutter 37.1
public sealed class PatientClientReadQueryTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task ListPatientPrescriptions_and_appointments_return_empty_for_new_patient()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "List Patient",
                null,
                $"list-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.OrderByDescending(p => p.CreatedAtUtc).FirstAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var prescriptions = await _host.Sender.Send(new ListPatientPrescriptionsQuery(), CancellationToken.None);
        var appointments = await _host.Sender.Send(new ListPatientAppointmentsQuery(), CancellationToken.None);

        Assert.Empty(prescriptions);
        Assert.Empty(appointments);
    }

    [Fact]
    public async Task ListPublicDoctorAvailabilitySlots_throws_when_doctor_missing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _host.Sender.Send(new ListPublicDoctorAvailabilitySlotsQuery(Guid.CreateVersion7()), CancellationToken.None));
    }
}
