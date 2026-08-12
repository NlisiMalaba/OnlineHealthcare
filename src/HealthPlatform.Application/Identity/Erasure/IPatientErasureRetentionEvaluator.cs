namespace HealthPlatform.Application.Identity.Erasure;

public sealed record PatientErasureRetentionResult(
    bool CanErase,
    IReadOnlyList<string> BlockingReasons)
{
    public static PatientErasureRetentionResult Allowed() => new(true, []);

    public static PatientErasureRetentionResult Blocked(params string[] reasons) =>
        new(false, reasons);
}

public interface IPatientErasureRetentionEvaluator
{
    Task<PatientErasureRetentionResult> EvaluateAsync(Guid patientId, CancellationToken ct);
}
