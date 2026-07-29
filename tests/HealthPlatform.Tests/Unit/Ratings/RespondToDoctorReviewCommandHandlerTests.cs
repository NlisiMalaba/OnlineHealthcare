using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Ratings.RespondToDoctorReview;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class RespondToDoctorReviewCommandHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Respond_persists_public_response_on_published_review()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Great consultation."),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.DoctorUserId;
        var responded = await _host.Sender.Send(
            new RespondToDoctorReviewCommand(review.Id, "Thank you for your kind words."),
            CancellationToken.None);

        Assert.Equal("Thank you for your kind words.", responded.DoctorPublicResponse);
        Assert.NotNull(responded.DoctorPublicResponseAtUtc);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.Id == review.Id);
        Assert.Equal("Thank you for your kind words.", stored.DoctorPublicResponse);
        Assert.NotNull(stored.DoctorPublicResponseAtUtc);
    }

    [Fact]
    public async Task Respond_rejects_when_doctor_does_not_own_review()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 4, "Helpful visit."),
            CancellationToken.None);

        var otherDoctorContext = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = otherDoctorContext.DoctorUserId;

        var exception = await Assert.ThrowsAsync<AccessDeniedException>(async () =>
            _ = await _host.Sender.Send(
                new RespondToDoctorReviewCommand(review.Id, "Thanks."),
                CancellationToken.None));

        Assert.Equal("REVIEW_RESPONSE_ACCESS_DENIED", exception.Code);
    }

    [Fact]
    public async Task Respond_rejects_duplicate_response()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Excellent."),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.DoctorUserId;
        await _host.Sender.Send(
            new RespondToDoctorReviewCommand(review.Id, "First response."),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<DomainException>(async () =>
            _ = await _host.Sender.Send(
                new RespondToDoctorReviewCommand(review.Id, "Second response."),
                CancellationToken.None));

        Assert.Equal("REVIEW_RESPONSE_NOT_ALLOWED", exception.Code);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.Id == review.Id);
        Assert.Equal("First response.", stored.DoctorPublicResponse);
    }

    [Fact]
    public async Task Respond_rejects_prohibited_content()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 3, "Average visit."),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.DoctorUserId;
        var exception = await Assert.ThrowsAsync<DomainException>(async () =>
            _ = await _host.Sender.Send(
                new RespondToDoctorReviewCommand(review.Id, "This patient is a scammer."),
                CancellationToken.None));

        Assert.Equal("REVIEW_RESPONSE_NOT_ALLOWED", exception.Code);

        var stored = await _host.DbContext.DoctorReviews.SingleAsync(x => x.Id == review.Id);
        Assert.Null(stored.DoctorPublicResponse);
    }
}
