import 'dart:async';

import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';
import '../../realtime/queue_realtime_client.dart';
import '../../realtime/realtime_models.dart';

class PatientQueuePage extends StatefulWidget {
  const PatientQueuePage({super.key, required this.appointment});

  final PatientAppointment appointment;

  @override
  State<PatientQueuePage> createState() => _PatientQueuePageState();
}

class _PatientQueuePageState extends State<PatientQueuePage> {
  late final QueueRealtimeClient _realtime;
  StreamSubscription<QueuePositionUpdate>? _subscription;
  PatientQueueEntry? _entry;
  QueuePositionUpdate? _latest;
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<QueueRealtimeClient Function()>()();
    _bootstrap();
  }

  Future<void> _bootstrap() async {
    try {
      final entry = await context.read<PatientRepository>().joinClinicQueue(
            widget.appointment.appointmentId,
          );
      if (_realtime is DemoQueueRealtimeClient) {
        _realtime.bindAppointment(entry.appointmentId);
      }
      _subscription = _realtime.positionUpdates.listen((update) {
        if (!mounted) return;
        setState(() => _latest = update);
      });
      await _realtime.joinQueueEntry(entry.id);
      setState(() {
        _entry = entry;
        _latest = QueuePositionUpdate(
          queueEntryId: entry.id,
          appointmentId: entry.appointmentId,
          queuePosition: entry.queuePosition,
          estimatedWaitMinutes: entry.estimatedWaitMinutes,
          updatedAtUtc: entry.joinedAtUtc,
        );
      });
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  void dispose() {
    _subscription?.cancel();
    unawaited(_realtime.dispose());
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final update = _latest;
    return Scaffold(
      appBar: AppBar(title: const Text('Clinic queue')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(_error!)))
              : ListView(
                  padding: const EdgeInsets.all(24),
                  children: [
                    Text(
                      widget.appointment.doctorName,
                      style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w700),
                    ),
                    const SizedBox(height: 8),
                    Text('Live position updates via SignalR (demo cadence is accelerated).'),
                    const SizedBox(height: 24),
                    _StatCard(
                      label: 'Queue position',
                      value: '#${update?.queuePosition ?? _entry?.queuePosition ?? '-'}',
                    ),
                    const SizedBox(height: 12),
                    _StatCard(
                      label: 'Estimated wait',
                      value: '${update?.estimatedWaitMinutes ?? _entry?.estimatedWaitMinutes ?? 0} min',
                    ),
                    const SizedBox(height: 12),
                    _StatCard(
                      label: 'Last update',
                      value: (update?.updatedAtUtc ?? DateTime.now().toUtc()).toLocal().toString(),
                    ),
                    if ((update?.queuePosition ?? 99) <= 2) ...[
                      const SizedBox(height: 24),
                      Material(
                        color: Theme.of(context).colorScheme.secondary.withValues(alpha: 0.12),
                        borderRadius: BorderRadius.circular(12),
                        child: const Padding(
                          padding: EdgeInsets.all(16),
                          child: Text(
                            'You are near the front of the queue. Please proceed to the clinic reception.',
                          ),
                        ),
                      ),
                    ],
                  ],
                ),
    );
  }
}

class _StatCard extends StatelessWidget {
  const _StatCard({required this.label, required this.value});

  final String label;
  final String value;

  @override
  Widget build(BuildContext context) {
    return Material(
      color: Colors.white,
      borderRadius: BorderRadius.circular(16),
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(label, style: Theme.of(context).textTheme.bodyMedium),
            const SizedBox(height: 8),
            Text(value, style: Theme.of(context).textTheme.headlineMedium?.copyWith(fontWeight: FontWeight.w700)),
          ],
        ),
      ),
    );
  }
}
