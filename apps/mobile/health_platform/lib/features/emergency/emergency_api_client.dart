import 'dart:convert';

import 'package:http/http.dart' as http;

import '../../core/app_config.dart';
import '../../core/session/auth_session.dart';

/// Scaffold client for emergency SOS endpoints (Task 36 / 37.1).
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

class HttpEmergencyApiClient implements EmergencyApiClient {
  HttpEmergencyApiClient({required AuthSession session, http.Client? client})
      : _session = session,
        _client = client ?? http.Client();

  final AuthSession _session;
  final http.Client _client;

  @override
  Future<SosActivationResult> triggerManualSos({
    double? latitude,
    double? longitude,
    String? triggerReason,
  }) async {
    final response = await _client.post(
      Uri.parse('${AppConfig.apiBaseUrl}/api/v1/emergency/sos'),
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        if (_session.accessToken != null) 'Authorization': 'Bearer ${_session.accessToken}',
      },
      body: jsonEncode({
        'latitude': latitude,
        'longitude': longitude,
        'triggerReason': triggerReason,
      }),
    );
    if (response.statusCode >= 400) {
      throw Exception('SOS request failed (${response.statusCode})');
    }
    final body = jsonDecode(response.body) as Map<String, dynamic>;
    final alert = body['alert'] as Map<String, dynamic>;
    return SosActivationResult(
      alertId: alert['id'] as String,
      locationAvailable: body['locationAvailable'] as bool? ?? false,
    );
  }

  @override
  Future<void> updateSosLocation({
    required String alertId,
    required double latitude,
    required double longitude,
  }) async {
    final response = await _client.post(
      Uri.parse('${AppConfig.apiBaseUrl}/api/v1/emergency/alerts/$alertId/location'),
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        if (_session.accessToken != null) 'Authorization': 'Bearer ${_session.accessToken}',
      },
      body: jsonEncode({'latitude': latitude, 'longitude': longitude}),
    );
    if (response.statusCode >= 400) {
      throw Exception('SOS location update failed (${response.statusCode})');
    }
  }
}
