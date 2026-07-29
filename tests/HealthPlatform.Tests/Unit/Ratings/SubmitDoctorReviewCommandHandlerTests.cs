using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class SubmitDoctorReviewCommandHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Submit_rating_after_telemedicine_session_end_persists_review()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;

        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Excellent consultation."),
            CancellationToken.None);

        Assert.Equal(context.AppointmentId, review.AppointmentId);
        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent consultation.", review.ReviewText);
        Assert.Equal("published", review.Status);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.Id == review.Id);
        Assert.Equal(context.AppointmentId, stored.AppointmentId);
    }

    [Fact]
    public async Task Submit_rating_rejects_duplicate_for_same_appointment()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;

        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 4, null),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ConflictException>(async () =>
            _ = await _host.Sender.Send(
                new SubmitDoctorReviewCommand(context.AppointmentId, 2, "Changed my mind."),
                CancellationToken.None));

        Assert.Equal("DUPLICATE_RATING", exception.Code);

        var original = await _host.DbContext.DoctorReviews.SingleAsync(x => x.AppointmentId == context.AppointmentId);
        Assert.Equal(4, original.Rating);
        Assert.Null(original.ReviewText);
    }

    [Fact]
    public async Task Submit_rating_rejects_when_appointment_not_completed()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.PatientUserId;

        var exception = await Assert.ThrowsAsync<DomainException>(async () =>
            _ = await _host.Sender.Send(
                new SubmitDoctorReviewCommand(context.AppointmentId, 3, null),
                CancellationToken.None));

        Assert.Equal("APPOINTMENT_NOT_COMPLETED", exception.Code);
        Assert.Equal(AppointmentStatus.Confirmed, (await _host.DbContext.Appointments.SingleAsync(
            x => x.Id == context.AppointmentId)).Status);
    }

    [Fact]
    public async Task Ending_telemedicine_session_prompts_patient_to_rate()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        Assert.Single(_host.AppointmentRatingPromptNotifier.Calls);
        var prompt = _host.AppointmentRatingPromptNotifier.Calls[0];
        Assert.Equal(context.PatientUserId, prompt.PatientUserId);
        Assert.Equal(context.AppointmentId, prompt.AppointmentId);
    }

    [Fact]
    public async Task Submit_review_with_prohibited_content_is_flagged()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;

        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 1, "This doctor is a scammer."),
            CancellationToken.None);

        Assert.Equal("flagged", review.Status);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.Id == review.Id);
        Assert.Equal(DoctorReviewStatus.Flagged, stored.Status);
    }

    [Fact]
    public async Task Flagged_reviews_are_excluded_from_published_list()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var appointment = await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId);

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var published = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Excellent consultation."),
            CancellationToken.None);

        var flagged = DoctorReview.Submit(
            Guid.CreateVersion7(),
            appointment.PatientId,
            appointment.DoctorId,
            1,
            "Please go die.",
            DateTime.UtcNow);
        await _host.GetRequiredService<Application.Ratings.IDoctorReviewRepository>()
            .AddAsync(flagged, CancellationToken.None);

        var listed = await _host.Sender.Send(
            new ListPublishedDoctorReviewsQuery(appointment.DoctorId),
            CancellationToken.None);

        Assert.Single(listed);
        Assert.Equal(published.Id, listed[0].Id);
        Assert.DoesNotContain(listed, item => item.Id == flagged.Id);
        Assert.All(listed, item => Assert.Equal("published", item.Status));
    }
}
