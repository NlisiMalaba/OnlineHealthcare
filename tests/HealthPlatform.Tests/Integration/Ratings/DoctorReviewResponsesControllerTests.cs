using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Ratings;

public sealed class DoctorReviewResponsesControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task RespondAsync_persists_doctor_public_response()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var review = await _host.Sender.Send(
            new SubmitDoctorReviewCommand(context.AppointmentId, 5, "Very helpful."),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.DoctorUserId;
        var controller = new DoctorReviewResponsesController(_host.Sender);
        var result = await controller.RespondAsync(
            review.Id,
            new RespondToDoctorReviewRequest
            {
                ResponseText = "I appreciate your feedback."
            },
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsAssignableFrom<Application.Ratings.DoctorReviewDto>(ok.Value);
        Assert.Equal("I appreciate your feedback.", dto.DoctorPublicResponse);

        var publishedController = new PublishedDoctorReviewsController(_host.Sender);
        var doctorId = (await _host.DbContext.Appointments
            .SingleAsync(x => x.Id == context.AppointmentId)).DoctorId;
        var listResult = await publishedController.ListPublishedAsync(doctorId, CancellationToken.None);

        var listOk = Assert.IsType<OkObjectResult>(listResult.Result);
        var reviews = Assert.IsAssignableFrom<IReadOnlyList<Application.Ratings.DoctorReviewDto>>(listOk.Value);
        Assert.Single(reviews);
        Assert.Equal("I appreciate your feedback.", reviews[0].DoctorPublicResponse);
    }
}
