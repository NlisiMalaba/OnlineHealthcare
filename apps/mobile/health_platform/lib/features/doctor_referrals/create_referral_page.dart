import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';

class CreateReferralPage extends StatefulWidget {
  const CreateReferralPage({
    super.key,
    required this.patients,
    this.initialPatientId,
  });

  final List<DoctorPatientSummary> patients;
  final String? initialPatientId;

  @override
  State<CreateReferralPage> createState() => _CreateReferralPageState();
}

class _CreateReferralPageState extends State<CreateReferralPage> {
  late String? _patientId;
  final _reason = TextEditingController(text: 'Specialist review for hypertension.');
  final _clinicalNotes = TextEditingController();
  final _hospital = TextEditingController(text: 'Parirenyatwa Hospital');
  final _receivingDoctorId = TextEditingController();
  final _sections = <String>{'consultation_notes', 'prescriptions'};
  bool _consentCaptured = false;
  DateTime? _consentAtUtc;
  bool _busy = false;
  String? _error;

  static const _sectionOptions = [
    'consultation_notes',
    'prescriptions',
    'lab_results',
    'vitals',
  ];

  @override
  void initState() {
    super.initState();
    _patientId = widget.initialPatientId ??
        (widget.patients.isNotEmpty ? widget.patients.first.patientId : null);
  }

  @override
  void dispose() {
    _reason.dispose();
    _clinicalNotes.dispose();
    _hospital.dispose();
    _receivingDoctorId.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    final patientId = _patientId;
    if (patientId == null) {
      setState(() => _error = 'Select a patient.');
      return;
    }
    if (!_consentCaptured || _consentAtUtc == null) {
      setState(() => _error = 'Patient consent timestamp is required before dispatch.');
      return;
    }
    if (_sections.isEmpty) {
      setState(() => _error = 'Select at least one shared health-record section.');
      return;
    }
    final doctorId = _receivingDoctorId.text.trim();
    final hospital = _hospital.text.trim();
    if (doctorId.isEmpty && hospital.isEmpty) {
      setState(() => _error = 'Provide a receiving doctor ID or hospital name.');
      return;
    }

    setState(() {
      _busy = true;
      _error = null;
    });
    try {
      final referral = await context.read<DoctorRepository>().createReferral(
            patientId: patientId,
            receivingDoctorId: doctorId.isEmpty ? null : doctorId,
            receivingHospitalName: hospital.isEmpty ? null : hospital,
            reason: _reason.text.trim(),
            clinicalNotes: _clinicalNotes.text.trim().isEmpty ? null : _clinicalNotes.text.trim(),
            sharedHealthRecordSections: _sections.toList(),
            patientConsentAtUtc: _consentAtUtc!,
          );
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Referral ${referral.status}: ${referral.reason}')),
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
      appBar: AppBar(title: const Text('Create referral')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          DropdownButtonFormField<String>(
            value: _patientId,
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
          TextField(controller: _reason, decoration: const InputDecoration(labelText: 'Reason')),
          const SizedBox(height: 12),
          TextField(
            controller: _clinicalNotes,
            maxLines: 3,
            decoration: const InputDecoration(labelText: 'Clinical notes (optional)'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _hospital,
            decoration: const InputDecoration(labelText: 'Receiving hospital'),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _receivingDoctorId,
            decoration: const InputDecoration(labelText: 'Receiving doctor ID (optional)'),
          ),
          const SizedBox(height: 16),
          Text('Shared sections', style: Theme.of(context).textTheme.titleMedium),
          const SizedBox(height: 8),
          ..._sectionOptions.map(
            (section) => CheckboxListTile(
              value: _sections.contains(section),
              title: Text(section),
              controlAffinity: ListTileControlAffinity.leading,
              onChanged: (checked) {
                setState(() {
                  if (checked == true) {
                    _sections.add(section);
                  } else {
                    _sections.remove(section);
                  }
                });
              },
            ),
          ),
          SwitchListTile(
            title: const Text('Patient consent captured'),
            subtitle: Text(
              _consentAtUtc == null
                  ? 'Required before referral dispatch'
                  : 'Consent at ${_consentAtUtc!.toLocal()}',
            ),
            value: _consentCaptured,
            onChanged: (value) {
              setState(() {
                _consentCaptured = value;
                _consentAtUtc = value ? DateTime.now().toUtc() : null;
              });
            },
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
                : const Text('Create referral'),
          ),
        ],
      ),
    );
  }
}
