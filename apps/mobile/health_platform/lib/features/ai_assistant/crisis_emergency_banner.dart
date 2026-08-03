import 'package:flutter/material.dart';
import 'package:flutter/services.dart';

import '../../data/ai_models.dart';
import '../emergency/sos_home_page.dart';

class CrisisEmergencyBanner extends StatelessWidget {
  const CrisisEmergencyBanner({
    super.key,
    required this.protocol,
    this.onDismiss,
  });

  final CrisisProtocolResult protocol;
  final VoidCallback? onDismiss;

  @override
  Widget build(BuildContext context) {
    if (!protocol.triggered) return const SizedBox.shrink();
    final theme = Theme.of(context);
    return Material(
      color: const Color(0xFF7A1F1F),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                const Icon(Icons.warning_amber_rounded, color: Colors.white),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    'Emergency support',
                    style: theme.textTheme.titleMedium?.copyWith(
                      color: Colors.white,
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                ),
                if (onDismiss != null)
                  IconButton(
                    onPressed: onDismiss,
                    icon: const Icon(Icons.close, color: Colors.white70),
                  ),
              ],
            ),
            const SizedBox(height: 8),
            Text(
              protocol.emergencyServicesPrompt.isEmpty
                  ? 'If you are in immediate danger, contact your local emergency services now.'
                  : protocol.emergencyServicesPrompt,
              style: const TextStyle(color: Colors.white),
            ),
            const SizedBox(height: 12),
            ...protocol.helplines.map(
              (line) => Padding(
                padding: const EdgeInsets.only(bottom: 8),
                child: Row(
                  children: [
                    Expanded(
                      child: Text(
                        '${line.name}: ${line.phoneNumber}',
                        style: const TextStyle(color: Colors.white),
                      ),
                    ),
                    TextButton(
                      onPressed: () async {
                        await Clipboard.setData(ClipboardData(text: line.phoneNumber));
                        if (!context.mounted) return;
                        ScaffoldMessenger.of(context).showSnackBar(
                          SnackBar(content: Text('Copied ${line.phoneNumber}. Call emergency services now.')),
                        );
                      },
                      child: const Text('Copy', style: TextStyle(color: Colors.white)),
                    ),
                  ],
                ),
              ),
            ),
            FilledButton.tonal(
              onPressed: () {
                Navigator.of(context).push(
                  MaterialPageRoute(builder: (_) => const SosHomePage()),
                );
              },
              child: const Text('Open SOS'),
            ),
          ],
        ),
      ),
    );
  }
}
