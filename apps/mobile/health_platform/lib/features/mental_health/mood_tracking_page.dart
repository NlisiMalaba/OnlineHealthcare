import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/specialty_care_repository.dart';
import '../../data/specialty_models.dart';
import '../ai_assistant/ai_assistant_page.dart';
import '../ai_assistant/crisis_emergency_banner.dart';
import '../search/doctor_search_page.dart';

class MoodTrackingPage extends StatefulWidget {
  const MoodTrackingPage({super.key});

  @override
  State<MoodTrackingPage> createState() => _MoodTrackingPageState();
}

class _MoodTrackingPageState extends State<MoodTrackingPage> {
  int _rating = 3;
  final _notes = TextEditingController();
  List<MoodLogItem> _logs = const [];
  List<({DateTime at, int rating})> _chart = const [];
  bool _loading = true;
  bool _promptTherapy = false;

  @override
  void initState() {
    super.initState();
    _reload();
  }

  @override
  void dispose() {
    _notes.dispose();
    super.dispose();
  }

  Future<void> _reload() async {
    setState(() => _loading = true);
    final repo = context.read<SpecialtyCareRepository>();
    final logs = await repo.listMoodLogs();
    final chart = await repo.getMoodChart();
    if (!mounted) return;
    setState(() {
      _logs = logs;
      _chart = chart;
      _loading = false;
    });
  }

  Future<void> _submit() async {
    final result = await context.read<SpecialtyCareRepository>().createMoodLog(
          rating: _rating,
          notes: _notes.text.trim().isEmpty ? null : _notes.text.trim(),
        );
    if (!mounted) return;
    if (result.crisisProtocol.triggered) {
      await showModalBottomSheet<void>(
        context: context,
        isScrollControlled: true,
        builder: (_) => CrisisEmergencyBanner(protocol: result.crisisProtocol),
      );
    }
    setState(() => _promptTherapy = result.promptTherapyBooking);
    _notes.clear();
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Mood tracking')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Text('How are you feeling?', style: Theme.of(context).textTheme.titleLarge),
                const SizedBox(height: 8),
                Wrap(
                  spacing: 8,
                  children: List.generate(5, (i) {
                    final value = i + 1;
                    return ChoiceChip(
                      label: Text('$value'),
                      selected: _rating == value,
                      onSelected: (_) => setState(() => _rating = value),
                    );
                  }),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: _notes,
                  maxLines: 3,
                  decoration: const InputDecoration(
                    labelText: 'Notes (optional)',
                    alignLabelWithHint: true,
                  ),
                ),
                const SizedBox(height: 12),
                FilledButton(onPressed: _submit, child: const Text('Save mood log')),
                if (_promptTherapy) ...[
                  const SizedBox(height: 16),
                  Material(
                    color: Theme.of(context).colorScheme.secondary.withValues(alpha: 0.12),
                    borderRadius: BorderRadius.circular(12),
                    child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Mental health resources',
                            style: Theme.of(context).textTheme.titleMedium,
                          ),
                          const SizedBox(height: 8),
                          const Text(
                            'Your last 3 mood logs were rated 1. Consider booking a therapy session or talking with the AI Assistant.',
                          ),
                          const SizedBox(height: 12),
                          Wrap(
                            spacing: 8,
                            children: [
                              FilledButton.tonal(
                                onPressed: () {
                                  Navigator.of(context).push(
                                    MaterialPageRoute(builder: (_) => const DoctorSearchPage()),
                                  );
                                },
                                child: const Text('Find a therapist'),
                              ),
                              OutlinedButton(
                                onPressed: () {
                                  Navigator.of(context).push(
                                    MaterialPageRoute(builder: (_) => const AiAssistantPage()),
                                  );
                                },
                                child: const Text('AI Assistant'),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ),
                  ),
                ],
                const SizedBox(height: 24),
                Text('Mood chart', style: Theme.of(context).textTheme.titleMedium),
                const SizedBox(height: 8),
                if (_chart.isEmpty)
                  const Text('No mood data yet.')
                else
                  SizedBox(
                    height: 120,
                    child: Row(
                      crossAxisAlignment: CrossAxisAlignment.end,
                      children: _chart.take(14).toList().reversed.map((point) {
                        return Expanded(
                          child: Padding(
                            padding: const EdgeInsets.symmetric(horizontal: 2),
                            child: Container(
                              height: point.rating * 20.0,
                              decoration: BoxDecoration(
                                color: Theme.of(context).colorScheme.primary.withValues(alpha: 0.7),
                                borderRadius: BorderRadius.circular(4),
                              ),
                            ),
                          ),
                        );
                      }).toList(),
                    ),
                  ),
                const SizedBox(height: 24),
                Text('Recent logs', style: Theme.of(context).textTheme.titleMedium),
                ..._logs.take(10).map(
                  (log) => ListTile(
                    contentPadding: EdgeInsets.zero,
                    title: Text('Rating ${log.rating}'),
                    subtitle: Text(
                      '${log.loggedAtUtc.toLocal()}${log.notes == null ? '' : '\n${log.notes}'}',
                    ),
                    isThreeLine: log.notes != null,
                  ),
                ),
              ],
            ),
    );
  }
}
