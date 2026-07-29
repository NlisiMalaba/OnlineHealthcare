using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Ratings.EventHandlers;
using HealthPlatform.Application.Ratings.Notifications;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Tests.Support;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class DoctorReviewSubmittedRatingRecalculationNotificationHandlerTests
{
    [Fact]
    public async Task Handle_schedules_recalculation_for_published_review()
    {
        var scheduler = new CapturingDoctorRatingRecalculationScheduler();
        var handler = new DoctorReviewSubmittedRatingRecalculationNotificationHandler(scheduler);
        var doctorId = Guid.NewGuid();

        await handler.Handle(
            new DoctorReviewSubmittedNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                doctorId,
                5,
                DoctorReviewStatus.Published,
                DateTime.UtcNow,
                DateTime.UtcNow),
            CancellationToken.None);

        Assert.Single(scheduler.ScheduledDoctorIds);
        Assert.Equal(doctorId, scheduler.ScheduledDoctorIds[0]);
    }

    [Fact]
    public async Task Handle_skips_recalculation_for_flagged_review()
    {
        var scheduler = new CapturingDoctorRatingRecalculationScheduler();
        var handler = new DoctorReviewSubmittedRatingRecalculationNotificationHandler(scheduler);

        await handler.Handle(
            new DoctorReviewSubmittedNotification(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                1,
                DoctorReviewStatus.Flagged,
                DateTime.UtcNow,
                DateTime.UtcNow),
            CancellationToken.None);

        Assert.Empty(scheduler.ScheduledDoctorIds);
    }
}
