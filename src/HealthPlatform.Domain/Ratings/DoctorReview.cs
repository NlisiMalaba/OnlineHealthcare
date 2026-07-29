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

    public static DoctorReview Submit(
        Guid appointmentId,
        Guid patientId,
        Guid doctorId,
        int rating,
        string? reviewText,
        DateTime submittedAtUtc)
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

        var status = ProhibitedReviewContentPolicies.ContainsProhibitedContent(normalizedReviewText)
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

    private static void EnsureUtcTimestamp(DateTime value, string parameterName)
    {
        if (value == default || value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
