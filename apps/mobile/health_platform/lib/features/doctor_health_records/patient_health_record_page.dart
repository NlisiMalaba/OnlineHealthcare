import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/api_exception.dart';
import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';

class PatientHealthRecordPage extends StatefulWidget {
  const PatientHealthRecordPage({super.key, required this.patient});

  final DoctorPatientSummary patient;

  @override
  State<PatientHealthRecordPage> createState() => _PatientHealthRecordPageState();
}

class _PatientHealthRecordPageState extends State<PatientHealthRecordPage> {
  late Future<DoctorHealthRecordView> _future;
  final _note = TextEditingController();
  bool _busy = false;

  @override
  void initState() {
    super.initState();
    _future = context.read<DoctorRepository>().getPatientHealthRecord(widget.patient.patientId);
  }

  @override
  void dispose() {
    _note.dispose();
    super.dispose();
  }

  Future<void> _reload() async {
    setState(() {
      _future = context.read<DoctorRepository>().getPatientHealthRecord(widget.patient.patientId);
    });
    await _future;
  }

  Future<void> _addNote(String healthRecordId) async {
    final text = _note.text.trim();
    if (text.isEmpty) return;
    setState(() => _busy = true);
    try {
      await context.read<DoctorRepository>().addConsultationNote(
            healthRecordId: healthRecordId,
            notes: text,
          );
      _note.clear();
      await _reload();
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Consultation note added.')),
      );
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(widget.patient.patientName)),
      body: FutureBuilder<DoctorHealthRecordView>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            final error = snapshot.error;
            final denied = error is ApiException && error.code == 'ACCESS_DENIED';
            return Padding(
              padding: const EdgeInsets.all(24),
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Icon(
                    denied ? Icons.lock_outline : Icons.error_outline,
                    size: 48,
                    color: Theme.of(context).colorScheme.error,
                  ),
                  const SizedBox(height: 16),
                  Text(
                    denied
                        ? 'Access denied'
                        : 'Unable to load health record',
                    style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700),
                  ),
                  const SizedBox(height: 8),
                  Text(
                    denied
                        ? 'You need an active HealthRecordAccess grant for this patient. Denials are audited.'
                        : error.toString(),
                    textAlign: TextAlign.center,
                  ),
                ],
              ),
            );
          }

          final record = snapshot.data!;
          return Column(
            children: [
              Expanded(
                child: RefreshIndicator(
                  onRefresh: _reload,
                  child: ListView(
                    padding: const EdgeInsets.all(16),
                    children: [
                      Text(
                        'Health record',
                        style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700),
                      ),
                      const SizedBox(height: 4),
                      Text('Created ${record.createdAtUtc.toLocal()}'),
                      const SizedBox(height: 16),
                      if (record.entries.isEmpty)
                        const Text('No entries yet.')
                      else
                        ...record.entries.map(
                          (entry) => Padding(
                            padding: const EdgeInsets.only(bottom: 12),
                            child: Material(
                              color: Colors.white,
                              borderRadius: BorderRadius.circular(12),
                              child: ListTile(
                                title: Text(entry.entryType),
                                subtitle: Text(entry.summary),
                                trailing: Text(
                                  entry.isVisibleToPatient ? 'Visible' : 'Private',
                                  style: Theme.of(context).textTheme.bodySmall,
                                ),
                              ),
                            ),
                          ),
                        ),
                    ],
                  ),
                ),
              ),
              SafeArea(
                child: Padding(
                  padding: const EdgeInsets.all(16),
                  child: Column(
                    children: [
                      TextField(
                        controller: _note,
                        maxLines: 3,
                        decoration: const InputDecoration(
                          labelText: 'Consultation note',
                          alignLabelWithHint: true,
                        ),
                      ),
                      const SizedBox(height: 12),
                      FilledButton(
                        onPressed: _busy ? null : () => _addNote(record.healthRecordId),
                        child: _busy
                            ? const SizedBox(
                                height: 20,
                                width: 20,
                                child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                              )
                            : const Text('Add note'),
                      ),
                    ],
                  ),
                ),
              ),
            ],
          );
        },
      ),
    );
  }
}
