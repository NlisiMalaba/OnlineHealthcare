import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/specialty_care_repository.dart';
import '../../data/specialty_models.dart';

class WellnessPage extends StatefulWidget {
  const WellnessPage({super.key});

  @override
  State<WellnessPage> createState() => _WellnessPageState();
}

class _WellnessPageState extends State<WellnessPage> {
  List<HealthGoalItem> _goals = const [];
  List<CarePlanItem> _plans = const [];
  List<WellnessEntryItem> _entries = const [];
  bool _loading = true;
  final _value = TextEditingController(text: '5000');
  String _metric = 'Steps';

  @override
  void initState() {
    super.initState();
    _reload();
  }

  @override
  void dispose() {
    _value.dispose();
    super.dispose();
  }

  Future<void> _reload() async {
    setState(() => _loading = true);
    final repo = context.read<SpecialtyCareRepository>();
    final goals = await repo.listHealthGoals();
    final plans = await repo.listCarePlans();
    final entries = await repo.listWellnessEntries();
    if (!mounted) return;
    setState(() {
      _goals = goals;
      _plans = plans;
      _entries = entries;
      _loading = false;
    });
  }

  Future<void> _recordEntry() async {
    final value = double.tryParse(_value.text.trim());
    if (value == null) return;
    final entry = await context.read<SpecialtyCareRepository>().recordWellnessEntry(
          metricType: _metric,
          value: value,
        );
    if (!mounted) return;
    final progress = entry.goalProgress.isEmpty
        ? 'Logged $_metric = $value'
        : entry.goalProgress
            .map((p) => '${p.metricType}: ${p.progressPercent.round()}%${p.isAchieved ? ' ✓' : ''}')
            .join(' · ');
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(progress)));
    await _reload();
  }

  Future<void> _addGoal() async {
    await context.read<SpecialtyCareRepository>().createHealthGoal(
          metricType: _metric,
          targetValue: double.tryParse(_value.text.trim()) ?? 8000,
        );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Wellness')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _reload,
              child: ListView(
                padding: const EdgeInsets.all(16),
                children: [
                  Text('Health goals', style: Theme.of(context).textTheme.titleLarge),
                  const SizedBox(height: 8),
                  ..._goals.map(
                    (g) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text('${g.customLabel ?? g.metricType}: ${g.targetValue} ${g.unit}'),
                      subtitle: Text(g.status),
                    ),
                  ),
                  const SizedBox(height: 12),
                  DropdownButtonFormField<String>(
                    value: _metric,
                    decoration: const InputDecoration(labelText: 'Metric'),
                    items: const [
                      DropdownMenuItem(value: 'Steps', child: Text('Steps')),
                      DropdownMenuItem(value: 'Weight', child: Text('Weight')),
                      DropdownMenuItem(value: 'SleepHours', child: Text('Sleep hours')),
                      DropdownMenuItem(value: 'WaterMl', child: Text('Water (ml)')),
                    ],
                    onChanged: (v) => setState(() => _metric = v ?? 'Steps'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _value,
                    keyboardType: TextInputType.number,
                    decoration: const InputDecoration(labelText: 'Value / target'),
                  ),
                  const SizedBox(height: 8),
                  Row(
                    children: [
                      Expanded(
                        child: FilledButton(onPressed: _recordEntry, child: const Text('Log entry')),
                      ),
                      const SizedBox(width: 8),
                      Expanded(
                        child: OutlinedButton(onPressed: _addGoal, child: const Text('Add goal')),
                      ),
                    ],
                  ),
                  const SizedBox(height: 24),
                  Text('Recent entries', style: Theme.of(context).textTheme.titleMedium),
                  ..._entries.take(5).map(
                    (e) => ListTile(
                      contentPadding: EdgeInsets.zero,
                      title: Text('${e.metricType}: ${e.value}'),
                      subtitle: Text(e.recordedAtUtc.toLocal().toString()),
                    ),
                  ),
                  const SizedBox(height: 24),
                  Text('Care plans', style: Theme.of(context).textTheme.titleLarge),
                  ..._plans.map((plan) {
                    return Card(
                      margin: const EdgeInsets.only(top: 8),
                      child: Padding(
                        padding: const EdgeInsets.all(12),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              '${plan.condition} · ${plan.percentComplete.round()}%',
                              style: Theme.of(context).textTheme.titleMedium,
                            ),
                            ...plan.tasks.map(
                              (task) => CheckboxListTile(
                                contentPadding: EdgeInsets.zero,
                                value: task.isCompleted,
                                title: Text(task.title),
                                subtitle: Text('Due ${task.dueDate.toLocal().toString().split(' ').first}'),
                                onChanged: task.isCompleted
                                    ? null
                                    : (_) async {
                                        await context.read<SpecialtyCareRepository>().completeCarePlanTask(
                                              carePlanId: plan.id,
                                              taskId: task.id,
                                            );
                                        await _reload();
                                      },
                              ),
                            ),
                          ],
                        ),
                      ),
                    );
                  }),
                ],
              ),
            ),
    );
  }
}
