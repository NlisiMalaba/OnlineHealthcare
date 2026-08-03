using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.HandleIotCollapseDetection;

/// <summary>
/// Scaffold for IoT-triggered collapse detection (Requirement 19.1 / 19.2).
/// Invoked by the future IoT adapter when a critical biometric reading indicates collapse.
/// </summary>
public sealed record HandleIotCollapseDetectionCommand(
    Guid PatientId,
    string TriggerReason,
    string? BiometricReadingType = null,
    double? ReadingValue = null,
    double? Latitude = null,
    double? Longitude = null) : IRequest<SosAlertResultDto>;
