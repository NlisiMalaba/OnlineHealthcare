using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HealthPlatform.Tests.Integration.Ratings;

public sealed class DoctorReviewsControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task SubmitAsync_creates_rating_for_completed_appointment()
    {
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(_host);
        _host.CurrentUser.UserId = context.DoctorUserId;

        await _host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        _host.CurrentUser.UserId = context.PatientUserId;
        var controller = new DoctorReviewsController(_host.Sender);
        var result = await controller.SubmitAsync(
            context.AppointmentId,
            new SubmitDoctorReviewRequest
            {
                Rating = 5,
                ReviewText = "Very helpful."
            },
            CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result.Result);
        var dto = Assert.IsAssignableFrom<Application.Ratings.DoctorReviewDto>(created.Value);
        Assert.Equal(5, dto.Rating);
        Assert.Equal("Very helpful.", dto.ReviewText);
    }
}
