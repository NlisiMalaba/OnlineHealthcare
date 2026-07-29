namespace HealthPlatform.API.Requests.Ratings;

public sealed class SubmitDoctorReviewRequest
{
    public required int Rating { get; init; }

    public string? ReviewText { get; init; }
}
