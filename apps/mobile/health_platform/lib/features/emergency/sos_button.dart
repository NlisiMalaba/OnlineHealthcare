import 'package:flutter/material.dart';

import 'emergency_api_client.dart';

/// Manual SOS control (Requirement 19.3 / 19.4 scaffold).
/// On activation, notifies platform → next-of-kin + emergency services webhook stub.
class SosButton extends StatefulWidget {
  const SosButton({
    super.key,
    required this.apiClient,
    this.latitude,
    this.longitude,
    this.onActivated,
  });

  final EmergencyApiClient apiClient;
  final double? latitude;
  final double? longitude;
  final ValueChanged<SosActivationResult>? onActivated;

  @override
  State<SosButton> createState() => _SosButtonState();
}

class _SosButtonState extends State<SosButton> {
  bool _busy = false;
  String? _status;

  Future<void> _activate() async {
    if (_busy) {
      return;
    }

    setState(() {
      _busy = true;
      _status = null;
    });

    try {
      final result = await widget.apiClient.triggerManualSos(
        latitude: widget.latitude,
        longitude: widget.longitude,
        triggerReason: 'Manual SOS activated from mobile app.',
      );

      if (widget.latitude != null && widget.longitude != null) {
        await widget.apiClient.updateSosLocation(
          alertId: result.alertId,
          latitude: widget.latitude!,
          longitude: widget.longitude!,
        );
      }

      widget.onActivated?.call(result);
      if (!mounted) {
        return;
      }

      setState(() {
        _status = result.locationAvailable
            ? 'SOS sent with GPS (alert ${result.alertId}).'
            : 'SOS sent without GPS (alert ${result.alertId}). Next-of-kin still notified.';
      });
    } catch (error) {
      if (!mounted) {
        return;
      }
      setState(() {
        _status = 'SOS failed. Try again or call local emergency services.';
      });
    } finally {
      if (mounted) {
        setState(() => _busy = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Column(
      mainAxisSize: MainAxisSize.min,
      children: [
        Semantics(
          button: true,
          label: 'Emergency SOS',
          child: Material(
            color: const Color(0xFFB00020),
            shape: const CircleBorder(),
            elevation: 4,
            child: InkWell(
              customBorder: const CircleBorder(),
              onTap: _busy ? null : _activate,
              child: SizedBox(
                width: 160,
                height: 160,
                child: Center(
                  child: _busy
                      ? const CircularProgressIndicator(color: Colors.white)
                      : Text(
                          'SOS',
                          style: theme.textTheme.headlineMedium?.copyWith(
                            color: Colors.white,
                            fontWeight: FontWeight.w800,
                            letterSpacing: 2,
                          ),
                        ),
                ),
              ),
            ),
          ),
        ),
        const SizedBox(height: 16),
        Text(
          'Hold for emergency help',
          style: theme.textTheme.titleMedium,
          textAlign: TextAlign.center,
        ),
        const SizedBox(height: 8),
        Text(
          'Alerts next of kin and emergency services. GPS is optional.',
          style: theme.textTheme.bodyMedium?.copyWith(
            color: theme.colorScheme.onSurfaceVariant,
          ),
          textAlign: TextAlign.center,
        ),
        if (_status != null) ...[
          const SizedBox(height: 16),
          Text(
            _status!,
            style: theme.textTheme.bodySmall,
            textAlign: TextAlign.center,
          ),
        ],
      ],
    );
  }
}
