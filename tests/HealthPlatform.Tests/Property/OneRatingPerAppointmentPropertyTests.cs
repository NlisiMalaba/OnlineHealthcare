using FsCheck.Xunit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Telemedicine.EndSession;
using HealthPlatform.Tests.Arbitraries;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Tests.Properties;

public sealed class OneRatingPerAppointmentPropertyTests
{
    // Feature: online-healthcare-platform, Property 28: One Rating Per Appointment
    [Property(Arbitrary = [typeof(DoctorReviewArbitraries)], MaxTest = 100)]
    public bool Second_rating_for_same_appointment_is_rejected_leaving_original_unchanged(
        DuplicateDoctorReviewCase input) =>
        RunOneRatingPerAppointmentInvariantAsync(input).GetAwaiter().GetResult();

    private static async Task<bool> RunOneRatingPerAppointmentInvariantAsync(DuplicateDoctorReviewCase input)
    {
        await using var host = new PatientRegistrationTestHost();
        var context = await TelemedicineSessionTestContextFactory.CreateActiveAsync(host);

        host.CurrentUser.UserId = context.DoctorUserId;
        await host.Sender.Send(
            new EndTelemedicineSessionCommand(context.AppointmentId),
            CancellationToken.None);

        host.CurrentUser.UserId = context.PatientUserId;
        var firstReview = await host.Sender.Send(
            new SubmitDoctorReviewCommand(
                context.AppointmentId,
                input.FirstRating,
                input.FirstReviewText),
            CancellationToken.None);

        try
        {
            await host.Sender.Send(
                new SubmitDoctorReviewCommand(
                    context.AppointmentId,
                    input.SecondRating,
                    input.SecondReviewText),
                CancellationToken.None);
            return false;
        }
        catch (ConflictException ex) when (ex.Code == DoctorReviewErrorCodes.DuplicateRating)
        {
        }
        catch (ConflictException)
        {
            return false;
        }

        var storedReviews = await host.DbContext.DoctorReviews
            .AsNoTracking()
            .Where(x => x.AppointmentId == context.AppointmentId)
            .ToListAsync();

        if (storedReviews.Count != 1)
        {
            return false;
        }

        var stored = storedReviews[0];
        return stored.Id == firstReview.Id
            && stored.Rating == input.FirstRating
            && stored.ReviewText == NormalizeReviewText(input.FirstReviewText);
    }

    private static string? NormalizeReviewText(string? reviewText) =>
        string.IsNullOrWhiteSpace(reviewText) ? null : reviewText.Trim();
}
