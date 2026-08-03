using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.ValueObjects;

namespace HealthPlatform.Domain.NextOfKin;

public sealed class EmergencyAlert : Entity
{
    private readonly List<EmergencyAlertContactDelivery> _contactDeliveries = [];

    private EmergencyAlert()
    {
        TriggerReason = string.Empty;
    }

    public Guid PatientId { get; private set; }

    public EmergencyAlertTriggerSource TriggerSource { get; private set; }

    public Guid? TriggeredByDoctorId { get; private set; }

    public Guid? AppointmentId { get; private set; }

    public string TriggerReason { get; private set; }

    public DateTime TriggeredAtUtc { get; private set; }

    public double? Latitude { get; private set; }

    public double? Longitude { get; private set; }

    public bool HasLocation => Latitude.HasValue && Longitude.HasValue;

    public DateTime? ResolvedAtUtc { get; private set; }

    public string? RespondingParty { get; private set; }

    public string? Outcome { get; private set; }

    public Guid? ResolvedByActorId { get; private set; }

    public bool IsResolved => ResolvedAtUtc.HasValue;

    public EmergencyAlertOverallStatus OverallStatus { get; private set; }

    public IReadOnlyCollection<EmergencyAlertContactDelivery> ContactDeliveries => _contactDeliveries;

    public static EmergencyAlert Create(
        Guid patientId,
        EmergencyAlertTriggerSource triggerSource,
        string triggerReason,
        DateTime triggeredAtUtc,
        Guid? triggeredByDoctorId = null,
        Guid? appointmentId = null,
        double? latitude = null,
        double? longitude = null)
    {
        if (patientId == Guid.Empty)
        {
            throw new ArgumentException("Patient id is required.", nameof(patientId));
        }

        if (string.IsNullOrWhiteSpace(triggerReason))
        {
            throw new ArgumentException("Trigger reason is required.", nameof(triggerReason));
        }

        if (triggeredAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Triggered time must be UTC.", nameof(triggeredAtUtc));
        }

        if (triggerSource == EmergencyAlertTriggerSource.Doctor && !triggeredByDoctorId.HasValue)
        {
            throw new ArgumentException("Doctor-triggered alerts require a doctor id.", nameof(triggeredByDoctorId));
        }

        if (latitude.HasValue != longitude.HasValue)
        {
            throw new ArgumentException("Latitude and longitude must both be provided or both omitted.");
        }

        double? normalizedLatitude = null;
        double? normalizedLongitude = null;
        if (latitude.HasValue && longitude.HasValue)
        {
            var point = new GeoPoint(latitude.Value, longitude.Value);
            normalizedLatitude = point.Latitude;
            normalizedLongitude = point.Longitude;
        }

        return new EmergencyAlert
        {
            Id = Guid.CreateVersion7(),
            PatientId = patientId,
            TriggerSource = triggerSource,
            TriggeredByDoctorId = triggeredByDoctorId,
            AppointmentId = appointmentId,
            TriggerReason = triggerReason.Trim(),
            TriggeredAtUtc = triggeredAtUtc,
            Latitude = normalizedLatitude,
            Longitude = normalizedLongitude,
            OverallStatus = EmergencyAlertOverallStatus.NoContacts
        };
    }

    public void RecordLocation(double latitude, double longitude)
    {
        var point = new GeoPoint(latitude, longitude);
        Latitude = point.Latitude;
        Longitude = point.Longitude;
        Touch();
    }

    public void MarkNoContactsAvailable()
    {
        OverallStatus = EmergencyAlertOverallStatus.NoContacts;
        Touch();
    }

    public void RecordContactDeliveries(IEnumerable<EmergencyAlertContactDelivery> deliveries)
    {
        ArgumentNullException.ThrowIfNull(deliveries);
        _contactDeliveries.Clear();
        _contactDeliveries.AddRange(deliveries);
        OverallStatus = ComputeOverallStatus(_contactDeliveries);
        Touch();
    }

    public void RefreshOverallStatus()
    {
        OverallStatus = ComputeOverallStatus(_contactDeliveries);
        Touch();
    }

    public void Resolve(
        DateTime resolvedAtUtc,
        string respondingParty,
        string outcome,
        Guid? resolvedByActorId = null)
    {
        if (IsResolved)
        {
            throw new EmergencyAlertAlreadyResolvedException(Id);
        }

        if (resolvedAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Resolved time must be UTC.", nameof(resolvedAtUtc));
        }

        if (string.IsNullOrWhiteSpace(respondingParty))
        {
            throw new ArgumentException("Responding party is required.", nameof(respondingParty));
        }

        if (string.IsNullOrWhiteSpace(outcome))
        {
            throw new ArgumentException("Outcome is required.", nameof(outcome));
        }

        ResolvedAtUtc = resolvedAtUtc;
        RespondingParty = respondingParty.Trim();
        Outcome = outcome.Trim();
        ResolvedByActorId = resolvedByActorId;
        Touch();
    }

    private static EmergencyAlertOverallStatus ComputeOverallStatus(
        IReadOnlyCollection<EmergencyAlertContactDelivery> deliveries)
    {
        if (deliveries.Count == 0)
        {
            return EmergencyAlertOverallStatus.NoContacts;
        }

        var allSucceeded = deliveries.All(delivery =>
            delivery.SmsStatus == EmergencyAlertChannelDeliveryStatus.Sent
            && delivery.PushStatus == EmergencyAlertChannelDeliveryStatus.Sent);

        if (allSucceeded)
        {
            return EmergencyAlertOverallStatus.Dispatched;
        }

        var allFailed = deliveries.All(delivery =>
            delivery.SmsStatus == EmergencyAlertChannelDeliveryStatus.Failed
            && delivery.PushStatus == EmergencyAlertChannelDeliveryStatus.Failed);

        return allFailed
            ? EmergencyAlertOverallStatus.Failed
            : EmergencyAlertOverallStatus.PartiallyFailed;
    }
}
