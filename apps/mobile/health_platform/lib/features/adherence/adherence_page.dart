import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class AdherencePage extends StatefulWidget {
  const AdherencePage({super.key});

  @override
  State<AdherencePage> createState() => _AdherencePageState();
}

class _AdherencePageState extends State<AdherencePage> {
  AdherenceSummary? _summary;
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    try {
      final summary = await context.read<PatientRepository>().getAdherenceSummary();
      setState(() => _summary = summary);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Adherence')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : ListView(
                  padding: const EdgeInsets.all(20),
                  children: [
                    Text(
                      '${(_summary!.adherenceRate * 100).toStringAsFixed(0)}% ${_summary!.period.toLowerCase()} adherence',
                      style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w700),
                    ),
                    const SizedBox(height: 8),
                    Text(
                      '${_summary!.takenDoses} taken · ${_summary!.missedDoses} missed · ${_summary!.totalDoses} total',
                    ),
                    const SizedBox(height: 24),
                    ..._summary!.schedules.map((schedule) {
                      return Material(
                        color: Colors.white,
                        borderRadius: BorderRadius.circular(12),
                        child: ListTile(
                          title: Text(schedule.medicationName),
                          subtitle: Text(
                            '${schedule.status} · ${(schedule.adherenceRate * 100).toStringAsFixed(0)}%'
                            '${schedule.nextDoseAtUtc == null ? '' : '\nNext: ${DateFormat.jm().format(schedule.nextDoseAtUtc!.toLocal())}'}',
                          ),
                          isThreeLine: schedule.nextDoseAtUtc != null,
                          trailing: schedule.nextDoseAtUtc == null
                              ? null
                              : TextButton(
                                  child: const Text('Confirm'),
                                  onPressed: () async {
                                    final messenger = ScaffoldMessenger.of(context);
                                    final repo = context.read<PatientRepository>();
                                    await repo.confirmDose(
                                      scheduleId: schedule.scheduleId,
                                      scheduledAtUtc: schedule.nextDoseAtUtc!,
                                    );
                                    if (!mounted) return;
                                    messenger.showSnackBar(
                                      const SnackBar(content: Text('Dose confirmed')),
                                    );
                                    _load();
                                  },
                                ),
                        ),
                      );
                    }),
                  ],
                ),
    );
  }
}
