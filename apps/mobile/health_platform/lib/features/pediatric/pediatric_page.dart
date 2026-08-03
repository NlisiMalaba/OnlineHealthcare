import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/specialty_care_repository.dart';
import '../../data/specialty_models.dart';

class PediatricPage extends StatefulWidget {
  const PediatricPage({super.key});

  @override
  State<PediatricPage> createState() => _PediatricPageState();
}

class _PediatricPageState extends State<PediatricPage> {
  List<ChildProfileItem> _children = const [];
  String? _selectedId;
  List<GrowthEntryItem> _growth = const [];
  List<VaccinationScheduleItem> _vaccines = const [];
  bool _loading = true;
  final _name = TextEditingController();
  final _height = TextEditingController();
  final _weight = TextEditingController();
  final _milestone = TextEditingController();

  ChildProfileItem? get _selected {
    if (_selectedId == null) return null;
    for (final child in _children) {
      if (child.id == _selectedId) return child;
    }
    return null;
  }

  @override
  void initState() {
    super.initState();
    _reload();
  }

  @override
  void dispose() {
    _name.dispose();
    _height.dispose();
    _weight.dispose();
    _milestone.dispose();
    super.dispose();
  }

  Future<void> _reload() async {
    setState(() => _loading = true);
    final children = await context.read<SpecialtyCareRepository>().listChildProfiles();
    if (!mounted) return;
    setState(() {
      _children = children;
      _selectedId ??= children.isEmpty ? null : children.first.id;
      _loading = false;
    });
    if (_selectedId != null) {
      await _loadChildDetails(_selectedId!);
    }
  }

  Future<void> _loadChildDetails(String childId) async {
    final repo = context.read<SpecialtyCareRepository>();
    final growth = await repo.listGrowthEntries(childId);
    final vaccines = await repo.listVaccinationSchedule(childId);
    if (!mounted) return;
    setState(() {
      _growth = growth;
      _vaccines = vaccines;
    });
  }

  Future<void> _createChild() async {
    final name = _name.text.trim();
    if (name.isEmpty) return;
    final child = await context.read<SpecialtyCareRepository>().createChildProfile(
          fullName: name,
          dateOfBirth: DateTime.now().toUtc().subtract(const Duration(days: 365)),
          bloodType: 'OPositive',
          knownAllergies: const [],
        );
    _name.clear();
    setState(() => _selectedId = child.id);
    await _reload();
  }

  Future<void> _recordGrowth() async {
    final child = _selected;
    if (child == null) return;
    final entry = await context.read<SpecialtyCareRepository>().recordGrowthEntry(
          childProfileId: child.id,
          heightCm: double.tryParse(_height.text.trim()),
          weightKg: double.tryParse(_weight.text.trim()),
          milestoneNote: _milestone.text.trim().isEmpty ? null : _milestone.text.trim(),
        );
    if (!mounted) return;
    if (entry.isOutOfRange) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Growth measurement outside expected range — consider a pediatric consult.'),
        ),
      );
    }
    _height.clear();
    _weight.clear();
    _milestone.clear();
    await _loadChildDetails(child.id);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Pediatric care')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Text('Child profiles', style: Theme.of(context).textTheme.titleLarge),
                const SizedBox(height: 8),
                TextField(
                  controller: _name,
                  decoration: const InputDecoration(labelText: 'Child full name'),
                ),
                const SizedBox(height: 8),
                FilledButton(onPressed: _createChild, child: const Text('Add child')),
                const SizedBox(height: 12),
                ..._children.map(
                  (child) => RadioListTile<String>(
                    value: child.id,
                    groupValue: _selectedId,
                    title: Text(child.fullName),
                    subtitle: Text(
                      'DOB ${child.dateOfBirth.toLocal().toString().split(' ').first}'
                      '${child.bloodType == null ? '' : ' · ${child.bloodType}'}',
                    ),
                    onChanged: (value) async {
                      setState(() => _selectedId = value);
                      if (value != null) await _loadChildDetails(value);
                    },
                  ),
                ),
                if (_selected != null) ...[
                  const SizedBox(height: 16),
                  Text('Growth entry', style: Theme.of(context).textTheme.titleMedium),
                  TextField(
                    controller: _height,
                    keyboardType: TextInputType.number,
                    decoration: const InputDecoration(labelText: 'Height (cm)'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _weight,
                    keyboardType: TextInputType.number,
                    decoration: const InputDecoration(labelText: 'Weight (kg)'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _milestone,
                    decoration: const InputDecoration(labelText: 'Milestone note'),
                  ),
                  const SizedBox(height: 8),
                  FilledButton.tonal(onPressed: _recordGrowth, child: const Text('Save growth')),
                  const SizedBox(height: 16),
                  Text('Growth history', style: Theme.of(context).textTheme.titleMedium),
                  ..._growth.map(
                    (g) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text(
                        '${g.heightCm ?? '-'} cm / ${g.weightKg ?? '-'} kg'
                        '${g.isOutOfRange ? ' · OUT OF RANGE' : ''}',
                      ),
                      subtitle: Text('Age ${g.ageMonthsAtRecording} mo · ${g.recordedAtUtc.toLocal()}'),
                    ),
                  ),
                  const SizedBox(height: 16),
                  Text('Vaccination schedule', style: Theme.of(context).textTheme.titleMedium),
                  ..._vaccines.map(
                    (v) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text(v.vaccineName),
                      subtitle: Text(
                        '${v.status} · due ${v.dueDate.toLocal().toString().split(' ').first}',
                      ),
                    ),
                  ),
                ],
              ],
            ),
    );
  }
}
