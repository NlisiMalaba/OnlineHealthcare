import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';

class DoctorQueuePage extends StatefulWidget {
  const DoctorQueuePage({super.key, this.embedded = false});

  final bool embedded;

  @override
  State<DoctorQueuePage> createState() => _DoctorQueuePageState();
}

class _DoctorQueuePageState extends State<DoctorQueuePage> {
  late Future<List<DoctorQueueEntry>> _future;
  bool _busy = false;

  @override
  void initState() {
    super.initState();
    _future = context.read<DoctorRepository>().listQueue();
  }

  Future<void> _reload([Future<List<DoctorQueueEntry>>? source]) async {
    setState(() {
      _future = source ?? context.read<DoctorRepository>().listQueue();
    });
    await _future;
  }

  Future<void> _run(Future<void> Function() action) async {
    setState(() => _busy = true);
    try {
      await action();
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final body = Column(
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 12, 16, 0),
          child: Wrap(
            spacing: 8,
            runSpacing: 8,
            children: [
              FilledButton.tonal(
                onPressed: _busy
                    ? null
                    : () => _run(() async {
                          await _reload(context.read<DoctorRepository>().advanceQueue());
                        }),
                child: const Text('Advance'),
              ),
              OutlinedButton(
                onPressed: _busy
                    ? null
                    : () => _run(() async {
                          await _reload(
                            context.read<DoctorRepository>().recalculateQueueDelay(15),
                          );
                          if (!context.mounted) return;
                          ScaffoldMessenger.of(context).showSnackBar(
                            const SnackBar(content: Text('Waits recalculated (+15 min delay).')),
                          );
                        }),
                child: const Text('Doctor delayed 15m'),
              ),
            ],
          ),
        ),
        Expanded(
          child: RefreshIndicator(
            onRefresh: _reload,
            child: FutureBuilder<List<DoctorQueueEntry>>(
              future: _future,
              builder: (context, snapshot) {
                if (snapshot.connectionState != ConnectionState.done) {
                  return const Center(child: CircularProgressIndicator());
                }
                if (snapshot.hasError) {
                  return ListView(
                    children: [
                      Padding(
                        padding: const EdgeInsets.all(24),
                        child: Text(snapshot.error.toString()),
                      ),
                    ],
                  );
                }

                final entries = snapshot.data ?? const [];
                if (entries.isEmpty) {
                  return ListView(
                    children: const [
                      SizedBox(height: 80),
                      Center(child: Text('Queue is empty.')),
                    ],
                  );
                }

                return ListView.separated(
                  padding: const EdgeInsets.all(16),
                  itemCount: entries.length,
                  separatorBuilder: (_, _) => const SizedBox(height: 8),
                  itemBuilder: (context, index) {
                    final entry = entries[index];
                    return Material(
                      color: Colors.white,
                      borderRadius: BorderRadius.circular(16),
                      child: Padding(
                        padding: const EdgeInsets.all(16),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              '#${entry.queuePosition} · ${entry.patientName}',
                              style: Theme.of(context)
                                  .textTheme
                                  .titleMedium
                                  ?.copyWith(fontWeight: FontWeight.w600),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              'Wait ~${entry.estimatedWaitMinutes} min · ${entry.arrivalStatus}',
                            ),
                            Text(entry.appointmentScheduledAtUtc.toLocal().toString()),
                            const SizedBox(height: 12),
                            Wrap(
                              spacing: 8,
                              children: [
                                FilledButton.tonal(
                                  onPressed: _busy
                                      ? null
                                      : () => _run(() async {
                                            await context
                                                .read<DoctorRepository>()
                                                .markQueueEntrySeen(entry.id);
                                            await _reload();
                                          }),
                                  child: const Text('Seen'),
                                ),
                                OutlinedButton(
                                  onPressed: _busy
                                      ? null
                                      : () => _run(() async {
                                            await context
                                                .read<DoctorRepository>()
                                                .markQueueEntryAbsent(entry.id);
                                            await _reload();
                                          }),
                                  child: const Text('Absent'),
                                ),
                              ],
                            ),
                          ],
                        ),
                      ),
                    );
                  },
                );
              },
            ),
          ),
        ),
      ],
    );

    if (widget.embedded) return body;
    return Scaffold(
      appBar: AppBar(title: const Text('Queue')),
      body: body,
    );
  }
}
