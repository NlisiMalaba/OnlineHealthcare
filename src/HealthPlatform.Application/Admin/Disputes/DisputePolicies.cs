namespace HealthPlatform.Application.Admin.Disputes;

public static class DisputeErrorCodes
{
    public const string DisputeNotFound = "DISPUTE_NOT_FOUND";
    public const string InvalidDisputeState = "INVALID_DISPUTE_STATE";
}

public static class AdminDisputePolicies
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
}
