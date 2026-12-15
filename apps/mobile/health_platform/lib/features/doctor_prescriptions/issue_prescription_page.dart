import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';

class IssuePrescriptionPage extends StatefulWidget {
  const IssuePrescriptionPage({
    super.key,
    required this.patients,
    this.initialPatientId,
  });

  final List<DoctorPatientSummary> patients;
  final String? initialPatientId;

  @override
  State<IssuePrescriptionPage> createState() => _IssuePrescriptionPageState();
}

class _IssuePrescriptionPageState extends State<IssuePrescriptionPage> {
  late String? _patientId;
  final _medication = TextEditingController(text: 'Amlodipine');
  final _dosage = TextEditingController(text: '5mg');
  final _frequency = TextEditingController(text: 'Once daily');
  final _duration = TextEditingController(text: '30');
  final _instructions = TextEditingController();
  bool _busy = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _patientId = widget.initialPatientId ??
        (widget.patients.isNotEmpty ? widget.patients.first.patientId : null);
  }

  @override
  void dispose() {
    _medication.dispose();
    _dosage.dispose();
    _frequency.dispose();
    _duration.dispose();
    _instructions.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    final patientId = _patientId;
    if (patientId == null) {
      setState(() => _error = 'Select a patient.');
      return;
    }
    final duration = int.tryParse(_duration.text.trim()) ?? 0;
    if (duration <= 0) {
      setState(() => _error = 'Duration must be a positive number of days.');
      return;
    }

    setState(() {
      _busy = true;
      _error = null;
    });
    try {
      final issued = await context.read<DoctorRepository>().issuePrescription(
            patientId: patientId,
            medicationName: _medication.text.trim(),
            dosage: _dosage.text.trim(),
            frequency: _frequency.text.trim(),
            durationDays: duration,
            specialInstructions: _instructions.text.trim().isEmpty ? null : _instructions.text.trim(),
          );
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Issued ${issued.medicationName} (${issued.status}).')),
      );
      Navigator.of(context).pop();
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Issue prescription')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          DropdownButtonFormField<String>(
            initialValue: _patientId,
            decoration: const InputDecoration(labelText: 'Patient'),
            items: widget.patients
                .map(
                  (p) => DropdownMenuItem(
                    value: p.patientId,
                    child: Text(p.patientName),
                  ),
                )
                .toList(),
            onChanged: (value) => setState(() => _patientId = value),
          ),
          const SizedBox(height: 12),
          TextField(controller: _medication, decoration: const InputDecoration(labelText: 'Medication')),
          const SizedBox(height: 12),
          TextField(controller: _dosage, decoration: const InputDecoration(labelText: 'Dosage')),
          const SizedBox(height: 12),
          TextField(controller: _frequency, decoration: const InputDecoration(labelText: 'Frequency')),
          const SizedBox(height: 12),
          TextField(
            controller: _duration,
            keyboardType: TextInputType.number,
            decoration: const InputDecoration(labelText: 'Duration (days)'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _instructions,
            maxLines: 3,
            decoration: const InputDecoration(labelText: 'Special instructions (optional)'),
          ),
          if (_error != null) ...[
            const SizedBox(height: 12),
            Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
          ],
          const SizedBox(height: 24),
          FilledButton(
            onPressed: _busy ? null : _submit,
            child: _busy
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                  )
                : const Text('Issue'),
          ),
        ],
      ),
    );
  }
}
