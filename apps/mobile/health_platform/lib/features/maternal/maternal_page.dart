import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/specialty_care_repository.dart';
import '../../data/specialty_models.dart';

class MaternalPage extends StatefulWidget {
  const MaternalPage({super.key});

  @override
  State<MaternalPage> createState() => _MaternalPageState();
}

class _MaternalPageState extends State<MaternalPage> {
  AntenatalRecordItem? _record;
  BirthPlanItem? _birthPlan;
  bool _loading = true;
  final _weeks = TextEditingController(text: '20');
  final _doctorId = TextEditingController(text: 'doc-1');
  final _labour = TextEditingController();
  final _delivery = TextEditingController(text: 'Vaginal if safe');
  final _pain = TextEditingController();
  final _postnatal = TextEditingController();

  @override
  void initState() {
    super.initState();
    _reload();
  }

  @override
  void dispose() {
    _weeks.dispose();
    _doctorId.dispose();
    _labour.dispose();
    _delivery.dispose();
    _pain.dispose();
    _postnatal.dispose();
    super.dispose();
  }

  Future<void> _reload() async {
    setState(() => _loading = true);
    final repo = context.read<SpecialtyCareRepository>();
    final record = await repo.getCurrentAntenatalRecord();
    BirthPlanItem? plan;
    if (record != null) {
      plan = await repo.getBirthPlan(record.id);
      if (plan != null) {
        _labour.text = plan.labourPreferences ?? '';
        _delivery.text = plan.deliveryMethod ?? '';
        _pain.text = plan.painManagement ?? '';
        _postnatal.text = plan.postnatalCare ?? '';
      }
    }
    if (!mounted) return;
    setState(() {
      _record = record;
      _birthPlan = plan;
      _loading = false;
    });
  }

  Future<void> _createRecord() async {
    final weeks = int.tryParse(_weeks.text.trim()) ?? 20;
    final due = DateTime.now().toUtc().add(Duration(days: (40 - weeks) * 7));
    await context.read<SpecialtyCareRepository>().createAntenatalRecord(
          estimatedDueDate: due,
          gestationalAgeWeeks: weeks,
          obstetricDoctorId: _doctorId.text.trim(),
        );
    await _reload();
  }

  Future<void> _saveBirthPlan() async {
    final record = _record;
    if (record == null) return;
    await context.read<SpecialtyCareRepository>().upsertBirthPlan(
          antenatalRecordId: record.id,
          labourPreferences: _labour.text.trim(),
          deliveryMethod: _delivery.text.trim(),
          painManagement: _pain.text.trim(),
          postnatalCare: _postnatal.text.trim(),
          create: _birthPlan == null,
        );
    if (!mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(content: Text('Birth plan saved. Obstetric doctor will be notified.')),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Maternal health')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                if (_record == null) ...[
                  Text('Create antenatal record', style: Theme.of(context).textTheme.titleLarge),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _weeks,
                    keyboardType: TextInputType.number,
                    decoration: const InputDecoration(labelText: 'Gestational age (weeks)'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _doctorId,
                    decoration: const InputDecoration(labelText: 'Obstetric doctor ID'),
                  ),
                  const SizedBox(height: 12),
                  FilledButton(onPressed: _createRecord, child: const Text('Create record')),
                ] else ...[
                  Text('Antenatal record', style: Theme.of(context).textTheme.titleLarge),
                  const SizedBox(height: 8),
                  Text(
                    'Due ${_record!.estimatedDueDate.toLocal().toString().split(' ').first} · '
                    '${_record!.gestationalAgeWeeks} weeks · ${_record!.status}',
                  ),
                  if (_record!.nextReminderAtUtc != null)
                    Text('Next reminder: ${_record!.nextReminderAtUtc!.toLocal()}'),
                  const SizedBox(height: 12),
                  Text('Recommended checkups', style: Theme.of(context).textTheme.titleMedium),
                  ..._record!.recommendedCheckups.map(
                    (c) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text(c.description),
                      subtitle: Text(
                        'Week ${c.gestationalAgeWeeks} · ${c.recommendedDate.toLocal().toString().split(' ').first}',
                      ),
                    ),
                  ),
                  const SizedBox(height: 24),
                  Text('Birth plan', style: Theme.of(context).textTheme.titleLarge),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _labour,
                    decoration: const InputDecoration(labelText: 'Labour preferences'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _delivery,
                    decoration: const InputDecoration(labelText: 'Delivery method'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _pain,
                    decoration: const InputDecoration(labelText: 'Pain management'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _postnatal,
                    decoration: const InputDecoration(labelText: 'Postnatal care'),
                  ),
                  const SizedBox(height: 12),
                  FilledButton(
                    onPressed: _saveBirthPlan,
                    child: Text(_birthPlan == null ? 'Create birth plan' : 'Update birth plan'),
                  ),
                ],
              ],
            ),
    );
  }
}
