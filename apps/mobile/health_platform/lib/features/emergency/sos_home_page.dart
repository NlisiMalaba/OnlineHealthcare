import 'package:flutter/material.dart';

import 'emergency_api_client.dart';
import 'sos_button.dart';

/// Scaffold home focused on the manual SOS control until Task 37 patient screens land.
class SosHomePage extends StatefulWidget {
  const SosHomePage({super.key, this.apiClient});

  final EmergencyApiClient? apiClient;

  @override
  State<SosHomePage> createState() => _SosHomePageState();
}

class _SosHomePageState extends State<SosHomePage> {
  late final EmergencyApiClient _apiClient =
      widget.apiClient ?? StubEmergencyApiClient();

  // Scaffold: GPS is not wired to a device plugin yet — leave null to exercise no-GPS path.
  double? get _latitude => null;
  double? get _longitude => null;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Emergency'),
      ),
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Center(
            child: SosButton(
              apiClient: _apiClient,
              latitude: _latitude,
              longitude: _longitude,
            ),
          ),
        ),
      ),
    );
  }
}
