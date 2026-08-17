namespace HealthPlatform.Infrastructure.Search;

internal static class ElasticsearchIndexCreateResult
{
    public static bool IsSuccessful(int? statusCode, string? responseBody)
    {
        if (statusCode is >= 200 and < 300)
        {
            return true;
        }

        return statusCode == 400
            && responseBody is not null
            && responseBody.Contains("resource_already_exists_exception", StringComparison.Ordinal);
    }
}
