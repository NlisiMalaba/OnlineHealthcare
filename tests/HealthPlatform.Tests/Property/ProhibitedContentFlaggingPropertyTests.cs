using FsCheck.Xunit;
using HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Domain.Ratings;
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Tests.Properties;

public sealed class ProhibitedContentFlaggingPropertyTests
{
    // Feature: online-healthcare-platform, Property 27: Prohibited Content Flagging
    [Property(Arbitrary = [typeof(ProhibitedReviewContentArbitraries)], MaxTest = 100)]
    public bool Prohibited_review_content_is_flagged_and_excluded_from_published_list(
        ProhibitedContentFlaggingCase input) =>
        RunProhibitedContentFlaggingInvariantAsync(input).GetAwaiter().GetResult();

    private static async Task<bool> RunProhibitedContentFlaggingInvariantAsync(
        ProhibitedContentFlaggingCase input)
    {
        var shouldFlag = input.Expectation == DoctorReviewModerationExpectation.Flagged;
        if (ProhibitedReviewContentPolicies.ContainsProhibitedContent(input.ReviewText) != shouldFlag)
        {
            return false;
        }

        await using var host = new PatientRegistrationTestHost();
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(host);

        host.CurrentUser.UserId = context.DoctorUserId;
        await host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        host.CurrentUser.UserId = context.PatientUserId;
        var submitted = await host.Sender.Send(
            new SubmitDoctorReviewCommand(
                context.AppointmentId,
                input.Rating,
                input.ReviewText),
            CancellationToken.None);

        var appointment = await host.DbContext.Appointments
            .AsNoTracking()
            .SingleAsync(x => x.Id == context.AppointmentId);

        var stored = await host.DbContext.DoctorReviews
            .AsNoTracking()
            .SingleAsync(x => x.Id == submitted.Id);

        var published = await host.Sender.Send(
            new ListPublishedDoctorReviewsQuery(appointment.DoctorId),
            CancellationToken.None);

        if (shouldFlag)
        {
            return submitted.Status == "flagged"
                && stored.Status == DoctorReviewStatus.Flagged
                && !published.Any(review => review.Id == submitted.Id);
        }

        return submitted.Status == "published"
            && stored.Status == DoctorReviewStatus.Published
            && published.Any(review => review.Id == submitted.Id);
    }
}
