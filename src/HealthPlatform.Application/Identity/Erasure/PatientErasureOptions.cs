namespace HealthPlatform.Application.Identity.Erasure;

public sealed class PatientErasureOptions
{
    public const string SectionName = "Compliance:PatientErasure";

    /// <summary>
    /// When true, erasure is rejected while the patient has future PendingPayment or Confirmed appointments.
    /// </summary>
    public bool BlockWhenFutureAppointmentsExist { get; set; } = true;

    /// <summary>
    /// When true, erasure is rejected while the patient has Pending payments, or Failed payments
    /// still inside their retention window (contact may be required for retry/collection).
    /// </summary>
    public bool BlockWhenPendingPaymentsExist { get; set; } = true;
}
