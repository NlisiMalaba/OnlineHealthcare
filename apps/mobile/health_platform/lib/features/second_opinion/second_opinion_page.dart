import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/patient_repository.dart';
import '../../data/specialty_care_repository.dart';
import '../../data/specialty_models.dart';

class SecondOpinionPage extends StatefulWidget {
  const SecondOpinionPage({super.key});

  @override
  State<SecondOpinionPage> createState() => _SecondOpinionPageState();
}

class _SecondOpinionPageState extends State<SecondOpinionPage> {
  List<SecondOpinionItem> _items = const [];
  String? _doctorId;
  final _sections = <String>{'consultation_notes', 'lab_results'};
  bool _loading = true;
  bool _busy = false;
  List<({String id, String name})> _doctors = const [];

  static const _sectionOptions = [
    'consultation_notes',
    'prescriptions',
    'lab_results',
    'vitals',
  ];

  @override
  void initState() {
    super.initState();
    _bootstrap();
  }

  Future<void> _bootstrap() async {
    setState(() => _loading = true);
    final doctors = await context.read<PatientRepository>().searchDoctors();
    final items = await context.read<SpecialtyCareRepository>().listSecondOpinions();
    if (!mounted) return;
    setState(() {
      _doctors = doctors
          .map((d) => (id: d.doctorId, name: '${d.name} · ${d.specialty}'))
          .toList();
      _doctorId = _doctors.isEmpty ? null : _doctors.first.id;
      _items = items;
      _loading = false;
    });
  }

  Future<void> _submit() async {
    final doctorId = _doctorId;
    if (doctorId == null || _sections.isEmpty) return;
    setState(() => _busy = true);
    try {
      final item = await context.read<SpecialtyCareRepository>().requestSecondOpinion(
            consultingDoctorId: doctorId,
            sharedSections: _sections.toList(),
          );
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Second opinion ${item.status}. Read-only access granted temporarily.')),
      );
      await _bootstrap();
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Second opinion')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Text(
                  'Share selected health-record sections with another doctor for a read-only second opinion.',
                  style: Theme.of(context).textTheme.bodyLarge,
                ),
                const SizedBox(height: 16),
                DropdownButtonFormField<String>(
                  value: _doctorId,
                  decoration: const InputDecoration(labelText: 'Consulting doctor'),
                  items: _doctors
                      .map((d) => DropdownMenuItem(value: d.id, child: Text(d.name)))
                      .toList(),
                  onChanged: (v) => setState(() => _doctorId = v),
                ),
                const SizedBox(height: 12),
                Text('Shared sections', style: Theme.of(context).textTheme.titleMedium),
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
                FilledButton(
                  onPressed: _busy ? null : _submit,
                  child: _busy
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                        )
                      : const Text('Request second opinion'),
                ),
                const SizedBox(height: 24),
                Text('Your requests', style: Theme.of(context).textTheme.titleMedium),
                if (_items.isEmpty)
                  const Text('No second opinion requests yet.')
                else
                  ..._items.map(
                    (item) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text('${item.status} · doctor ${item.consultingDoctorId}'),
                      subtitle: Text(
                        'Sections: ${item.sharedSections.join(', ')}\n'
                        'Created ${item.createdAtUtc.toLocal()}'
                        '${item.accessRevokedAtUtc == null ? '' : '\nAccess revoked ${item.accessRevokedAtUtc!.toLocal()}'}',
                      ),
                      isThreeLine: true,
                    ),
                  ),
              ],
            ),
    );
  }
}
