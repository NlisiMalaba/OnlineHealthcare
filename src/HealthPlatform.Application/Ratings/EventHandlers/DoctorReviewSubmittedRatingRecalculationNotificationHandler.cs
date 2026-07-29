using HealthPlatform.Application.Ratings.Notifications;
using HealthPlatform.Domain.Ratings;
using MediatR;

namespace HealthPlatform.Application.Ratings.EventHandlers;

public sealed class DoctorReviewSubmittedRatingRecalculationNotificationHandler(
    IDoctorRatingRecalculationScheduler scheduler)
    : INotificationHandler<DoctorReviewSubmittedNotification>
{
    public Task Handle(DoctorReviewSubmittedNotification notification, CancellationToken ct)
    {
        if (notification.Status != DoctorReviewStatus.Published)
        {
            return Task.CompletedTask;
        }

        scheduler.ScheduleRecalculation(notification.DoctorId);
        return Task.CompletedTask;
    }
}
