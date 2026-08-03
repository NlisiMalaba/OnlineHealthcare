import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'emergency_api_client.dart';
import 'sos_button.dart';

/// Manual SOS surface embedded in the patient shell (Requirement 19.3).
class SosHomePage extends StatelessWidget {
  const SosHomePage({super.key, this.apiClient});

  final EmergencyApiClient? apiClient;

  @override
  Widget build(BuildContext context) {
    final client = apiClient ?? context.read<EmergencyApiClient>();
    return SafeArea(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Center(
          child: SosButton(
            apiClient: client,
            latitude: null,
            longitude: null,
          ),
        ),
      ),
    );
  }
}
