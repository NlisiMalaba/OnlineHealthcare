using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Infrastructure.Ratings;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

/// <summary>
/// Targeted unit tests for duplicate rating rejection, moderation queue behaviour, and rating recalculation timing.
/// Requirements: 15.3, 15.5, 15.6
/// </summary>
public sealed class DoctorReviewRequirementTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    // Requirement 15.6 — one rating per completed appointment

    [Fact]
    public async Task Submit_second_rating_for_same_appointment_returns_duplicate_rating_conflict()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;

        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "First rating."),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ConflictException>(async () =>
            _ = await _host.Sender.Send(
                new SubmitDoctorReviewCommand(context.AppointmentId, 1, "Second rating."),
                CancellationToken.None));

        Assert.Equal(DoctorReviewErrorCodes.DuplicateRating, exception.Code);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.AppointmentId == context.AppointmentId);
        Assert.Equal(5, stored.Rating);
        Assert.Equal("First rating.", stored.ReviewText);
    }

    [Fact]
    public async Task Duplicate_rating_rejection_leaves_single_review_row_for_appointment()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;

        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 3, null),
            CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(async () =>
            _ = await _host.Sender.Send(
                new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Retry."),
                CancellationToken.None));

        Assert.Equal(1, await _host.DbContext.DoctorReviews.CountAsync(x => x.AppointmentId == context.AppointmentId));
    }

    // Requirement 15.5 — prohibited content flagged for moderation before publishing

    [Fact]
    public async Task Prohibited_review_is_flagged_and_held_in_moderation_queue()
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

        var moderationQueue = await _host.DbContext.DoctorReviews
            .Where(x => x.Status == DoctorReviewStatus.Flagged)
            .ToListAsync();

        Assert.Contains(moderationQueue, item => item.Id == review.Id);
    }

    [Fact]
    public async Task Flagged_reviews_in_moderation_queue_are_excluded_from_published_list()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var appointment = await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId);

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 1, "This doctor is a scammer."),
            CancellationToken.None);

        var flagged = DoctorReview.Submit(
            Guid.CreateVersion7(),
            appointment.PatientId,
            appointment.DoctorId,
            1,
            "Please go die.",
            DateTime.UtcNow);
        await _host.GetRequiredService<IDoctorReviewRepository>().AddAsync(flagged, CancellationToken.None);

        var published = await _host.Sender.Send(
            new ListPublishedDoctorReviewsQuery(appointment.DoctorId),
            CancellationToken.None);

        Assert.Empty(published);
        Assert.Equal(2, await _host.DbContext.DoctorReviews.CountAsync(
            x => x.DoctorId == appointment.DoctorId && x.Status == DoctorReviewStatus.Flagged));
    }

    [Fact]
    public async Task Flagged_review_submission_does_not_schedule_rating_recalculation()
    {
        _host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds.Clear();
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 1, "This doctor is a scammer."),
            CancellationToken.None);

        Assert.Empty(_host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds);
    }

    // Requirement 15.3 — average rating updated within 5 minutes of submission

    [Fact]
    public void Recalculation_delay_is_within_five_minute_requirement()
    {
        Assert.InRange(
            DoctorRatingPolicies.RecalculationDelayMinutes,
            1,
            DoctorRatingPolicies.MaxRecalculationDelayMinutes);

        var hangfireDelay = TimeSpan.FromMinutes(DoctorRatingPolicies.RecalculationDelayMinutes);
        Assert.True(hangfireDelay <= TimeSpan.FromMinutes(DoctorRatingPolicies.MaxRecalculationDelayMinutes));
    }

    [Fact]
    public void Hangfire_scheduler_implements_policy_defined_recalculation_delay()
    {
        var policyDelay = TimeSpan.FromMinutes(DoctorRatingPolicies.RecalculationDelayMinutes);

        Assert.Equal(TimeSpan.FromMinutes(1), policyDelay);
        Assert.True(policyDelay <= TimeSpan.FromMinutes(DoctorRatingPolicies.MaxRecalculationDelayMinutes));
        Assert.IsAssignableFrom<IDoctorRatingRecalculationScheduler>(
            new HangfireDoctorRatingRecalculationScheduler());
    }

    [Fact]
    public async Task Published_rating_submission_schedules_recalculation_for_doctor()
    {
        _host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds.Clear();
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var doctorId = (await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId)).DoctorId;

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 4, "Very helpful."),
            CancellationToken.None);

        Assert.Single(_host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds);
        Assert.Equal(doctorId, _host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds[0]);
    }

    [Fact]
    public async Task Scheduled_recalculation_updates_doctor_average_within_policy_window()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        var doctorId = (await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId)).DoctorId;
        var doctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        doctor.VerifyLicense();
        await _host.DbContext.SaveChangesAsync();

        _host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds.Clear();
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 4, "Great visit."),
            CancellationToken.None);

        Assert.Single(_host.DoctorRatingRecalculationScheduler.ScheduledDoctorIds);

        var recalculationService = _host.GetRequiredService<IDoctorRatingRecalculationService>();
        await recalculationService.RecalculateAsync(doctorId, CancellationToken.None);

        var updatedDoctor = await _host.DbContext.Doctors.SingleAsync(x => x.Id == doctorId);
        Assert.Equal(4m, updatedDoctor.AverageRating);
        Assert.Equal(1, updatedDoctor.TotalReviews);
        Assert.Single(_host.SearchService.DoctorUpserts);
    }
}
