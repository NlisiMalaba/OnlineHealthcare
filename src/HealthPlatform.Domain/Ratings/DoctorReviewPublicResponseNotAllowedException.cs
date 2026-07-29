namespace HealthPlatform.Domain.Ratings;

public sealed class DoctorReviewPublicResponseNotAllowedException(string message) : Exception(message);
