/// Scaffold client for emergency SOS endpoints (Task 36 — future phase).
/// Does not call live emergency services; posts to the platform API only.
abstract class EmergencyApiClient {
  Future<SosActivationResult> triggerManualSos({
    double? latitude,
    double? longitude,
    String? triggerReason,
  });

  Future<void> updateSosLocation({
    required String alertId,
    required double latitude,
    required double longitude,
  });
}

class SosActivationResult {
  const SosActivationResult({
    required this.alertId,
    required this.locationAvailable,
  });

  final String alertId;
  final bool locationAvailable;
}

/// In-memory stub used until auth + HTTP wiring land in Task 37.
class StubEmergencyApiClient implements EmergencyApiClient {
  String? lastAlertId;
  double? lastLatitude;
  double? lastLongitude;

  @override
  Future<SosActivationResult> triggerManualSos({
    double? latitude,
    double? longitude,
    String? triggerReason,
  }) async {
    lastLatitude = latitude;
    lastLongitude = longitude;
    lastAlertId = 'scaffold-sos-${DateTime.now().toUtc().millisecondsSinceEpoch}';
    return SosActivationResult(
      alertId: lastAlertId!,
      locationAvailable: latitude != null && longitude != null,
    );
  }

  @override
  Future<void> updateSosLocation({
    required String alertId,
    required double latitude,
    required double longitude,
  }) async {
    lastAlertId = alertId;
    lastLatitude = latitude;
    lastLongitude = longitude;
  }
}
