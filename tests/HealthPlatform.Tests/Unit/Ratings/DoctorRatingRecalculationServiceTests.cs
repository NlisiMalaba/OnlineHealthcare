using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class DoctorRatingRecalculationServiceTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Recalculate_updates_doctor_average_and_total_from_published_reviews()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var doctorId = (await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId)).DoctorId;
        var doctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        doctor.VerifyLicense();
        await _host.DbContext.SaveChangesAsync();

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 4, "Great doctor."),
            CancellationToken.None);

        var flagged = DoctorReview.Submit(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            doctorId,
            1,
            "Please go die.",
            DateTime.UtcNow);
        await _host.GetRequiredService<IDoctorReviewRepository>().AddAsync(flagged, CancellationToken.None);

        _host.SearchService.DoctorUpserts.Clear();
        var changed = await _host.GetRequiredService<IDoctorRatingRecalculationService>()
            .RecalculateAsync(doctorId, CancellationToken.None);

        Assert.True(changed);

        var updatedDoctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        Assert.Equal(4m, updatedDoctor.AverageRating);
        Assert.Equal(1, updatedDoctor.TotalReviews);
        Assert.Single(_host.SearchService.DoctorUpserts);
        Assert.Equal(doctorId, _host.SearchService.DoctorUpserts[0]);
    }

    [Fact]
    public async Task Recalculate_returns_false_when_published_summary_already_matches_doctor()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var doctorId = (await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId)).DoctorId;
        var doctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        doctor.VerifyLicense();
        await _host.DbContext.SaveChangesAsync();

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 3, "Good consultation."),
            CancellationToken.None);

        var recalculationService = _host.GetRequiredService<IDoctorRatingRecalculationService>();
        await recalculationService.RecalculateAsync(doctorId, CancellationToken.None);

        var flagged = DoctorReview.Submit(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            doctorId,
            1,
            "Please go die.",
            DateTime.UtcNow);
        await _host.GetRequiredService<IDoctorReviewRepository>().AddAsync(flagged, CancellationToken.None);

        _host.SearchService.DoctorUpserts.Clear();
        var changed = await recalculationService.RecalculateAsync(doctorId, CancellationToken.None);

        Assert.False(changed);
        Assert.Empty(_host.SearchService.DoctorUpserts);

        var updatedDoctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        Assert.Equal(3m, updatedDoctor.AverageRating);
        Assert.Equal(1, updatedDoctor.TotalReviews);
    }
}
