using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.Ratings.Events;

namespace HealthPlatform.Domain.Ratings;

public sealed class DoctorReview : Entity
{
    private DoctorReview()
    {
    }

    public Guid AppointmentId { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid DoctorId { get; private set; }

    public int Rating { get; private set; }

    public string? ReviewText { get; private set; }

    public DoctorReviewStatus Status { get; private set; }

    public string? DoctorPublicResponse { get; private set; }

    public DateTime? DoctorPublicResponseAtUtc { get; private set; }

    public static DoctorReview Submit(
        Guid appointmentId,
        Guid patientId,
        Guid doctorId,
        int rating,
        string? reviewText,
        DateTime submittedAtUtc,
        IReadOnlyList<string>? prohibitedTerms = null)
    {
        if (appointmentId == Guid.Empty)
        {
            throw new ArgumentException("Appointment id is required.", nameof(appointmentId));
        }

        if (patientId == Guid.Empty)
        {
            throw new ArgumentException("Patient id is required.", nameof(patientId));
        }

        if (doctorId == Guid.Empty)
        {
            throw new ArgumentException("Doctor id is required.", nameof(doctorId));
        }

        if (rating is < DoctorReviewPolicies.MinRating or > DoctorReviewPolicies.MaxRating)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rating),
                $"Rating must be between {DoctorReviewPolicies.MinRating} and {DoctorReviewPolicies.MaxRating}.");
        }

        EnsureUtcTimestamp(submittedAtUtc, nameof(submittedAtUtc));

        var normalizedReviewText = string.IsNullOrWhiteSpace(reviewText) ? null : reviewText.Trim();
        if (normalizedReviewText?.Length > DoctorReviewPolicies.MaxReviewTextLength)
        {
            throw new ArgumentException(
                $"Review text cannot exceed {DoctorReviewPolicies.MaxReviewTextLength} characters.",
                nameof(reviewText));
        }

        var terms = prohibitedTerms ?? ProhibitedReviewContentPolicies.Terms;
        var status = ProhibitedReviewContentPolicies.ContainsProhibitedContent(normalizedReviewText, terms)
            ? DoctorReviewStatus.Flagged
            : DoctorReviewStatus.Published;

        var review = new DoctorReview
        {
            Id = Guid.CreateVersion7(),
            AppointmentId = appointmentId,
            PatientId = patientId,
            DoctorId = doctorId,
            Rating = rating,
            ReviewText = normalizedReviewText,
            Status = status,
            CreatedAtUtc = submittedAtUtc,
            UpdatedAtUtc = submittedAtUtc
        };

        review.RaiseDomainEvent(new DoctorReviewSubmittedDomainEvent(
            review.Id,
            review.AppointmentId,
            review.PatientId,
            review.DoctorId,
            review.Rating,
            review.Status,
            submittedAtUtc));

        return review;
    }

    public void AddPublicResponse(
        string responseText,
        DateTime respondedAtUtc,
        IReadOnlyList<string>? prohibitedTerms = null)
    {
        if (Status != DoctorReviewStatus.Published)
        {
            throw new DoctorReviewPublicResponseNotAllowedException(
                "Only published reviews can receive a public response.");
        }

        if (DoctorPublicResponse is not null)
        {
            throw new DoctorReviewPublicResponseNotAllowedException(
                "A public response has already been submitted for this review.");
        }

        EnsureUtcTimestamp(respondedAtUtc, nameof(respondedAtUtc));

        if (string.IsNullOrWhiteSpace(responseText))
        {
            throw new ArgumentException("Response text is required.", nameof(responseText));
        }

        var normalizedResponseText = responseText.Trim();
        if (normalizedResponseText.Length > DoctorReviewPolicies.MaxPublicResponseLength)
        {
            throw new ArgumentException(
                $"Response text cannot exceed {DoctorReviewPolicies.MaxPublicResponseLength} characters.",
                nameof(responseText));
        }

        var terms = prohibitedTerms ?? ProhibitedReviewContentPolicies.Terms;
        if (ProhibitedReviewContentPolicies.ContainsProhibitedContent(normalizedResponseText, terms))
        {
            throw new DoctorReviewPublicResponseNotAllowedException(
                "The response contains prohibited content and cannot be published.");
        }

        DoctorPublicResponse = normalizedResponseText;
        DoctorPublicResponseAtUtc = respondedAtUtc;
        UpdatedAtUtc = respondedAtUtc;
    }

    private static void EnsureUtcTimestamp(DateTime value, string parameterName)
    {
        if (value == default || value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
