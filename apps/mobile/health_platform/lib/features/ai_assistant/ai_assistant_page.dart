import 'dart:async';

import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/ai_assistant_repository.dart';
import '../../data/ai_models.dart';
import 'crisis_emergency_banner.dart';
import 'voice_input_service.dart';

class AiAssistantPage extends StatefulWidget {
  const AiAssistantPage({super.key});

  @override
  State<AiAssistantPage> createState() => _AiAssistantPageState();
}

class _AiAssistantPageState extends State<AiAssistantPage> with SingleTickerProviderStateMixin {
  late final TabController _tabs;
  CrisisProtocolResult? _crisis;

  @override
  void initState() {
    super.initState();
    _tabs = TabController(length: 2, vsync: this);
  }

  @override
  void dispose() {
    _tabs.dispose();
    super.dispose();
  }

  void _onCrisis(CrisisProtocolResult protocol) {
    if (!protocol.triggered) return;
    setState(() => _crisis = protocol);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('AI Assistant'),
        bottom: TabBar(
          controller: _tabs,
          tabs: const [
            Tab(text: 'Chat'),
            Tab(text: 'Symptom check'),
          ],
        ),
      ),
      body: Column(
        children: [
          if (_crisis?.triggered == true)
            CrisisEmergencyBanner(
              protocol: _crisis!,
              onDismiss: () => setState(() => _crisis = null),
            ),
          Expanded(
            child: TabBarView(
              controller: _tabs,
              children: [
                _ChatTab(onCrisis: _onCrisis),
                _SymptomCheckTab(onCrisis: _onCrisis),
              ],
            ),
          ),
        ],
      ),
    );
  }
}

class _ChatMessage {
  const _ChatMessage({required this.text, required this.isUser, this.disclaimer});

  final String text;
  final bool isUser;
  final String? disclaimer;
}

class _ChatTab extends StatefulWidget {
  const _ChatTab({required this.onCrisis});

  final ValueChanged<CrisisProtocolResult> onCrisis;

  @override
  State<_ChatTab> createState() => _ChatTabState();
}

class _ChatTabState extends State<_ChatTab> {
  final _input = TextEditingController();
  final _messages = <_ChatMessage>[
    const _ChatMessage(
      text: 'Ask a general health question, or describe how you feel. Responses are informational only.',
      isUser: false,
    ),
  ];
  late final VoiceInputService _voice;
  StreamSubscription<VoiceInputState>? _voiceSub;
  bool _listening = false;
  bool _busy = false;
  AiInputModality _modality = AiInputModality.text;

  @override
  void initState() {
    super.initState();
    _voice = context.read<VoiceInputService Function()>()();
    _voiceSub = _voice.states.listen((state) {
      if (!mounted) return;
      setState(() {
        _listening = state.isListening;
        if (state.finalTranscript != null && state.finalTranscript!.isNotEmpty) {
          _input.text = state.finalTranscript!;
          _modality = AiInputModality.voice;
        }
      });
    });
  }

  @override
  void dispose() {
    _voiceSub?.cancel();
    unawaited(_voice.dispose());
    _input.dispose();
    super.dispose();
  }

  Future<void> _send() async {
    final text = _input.text.trim();
    if (text.isEmpty || _busy) return;
    setState(() {
      _messages.add(_ChatMessage(text: text, isUser: true));
      _busy = true;
      _input.clear();
    });
    try {
      final result = await context.read<AiAssistantRepository>().ask(question: text);
      widget.onCrisis(result.crisisProtocol);
      if (!mounted) return;
      setState(() {
        _messages.add(
          _ChatMessage(
            text: result.answer,
            isUser: false,
            disclaimer: result.disclaimer,
          ),
        );
        _modality = AiInputModality.text;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _messages.add(_ChatMessage(text: e.toString(), isUser: false));
      });
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _toggleVoice() async {
    if (_listening) {
      await _voice.stopListening();
      return;
    }
    await _voice.startListening();
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Expanded(
          child: ListView.builder(
            padding: const EdgeInsets.all(16),
            itemCount: _messages.length,
            itemBuilder: (context, index) {
              final message = _messages[index];
              return Align(
                alignment: message.isUser ? Alignment.centerRight : Alignment.centerLeft,
                child: Container(
                  margin: const EdgeInsets.only(bottom: 10),
                  padding: const EdgeInsets.all(12),
                  constraints: BoxConstraints(maxWidth: MediaQuery.sizeOf(context).width * 0.85),
                  decoration: BoxDecoration(
                    color: message.isUser
                        ? Theme.of(context).colorScheme.primary.withValues(alpha: 0.12)
                        : Colors.white,
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(message.text),
                      if (message.disclaimer != null) ...[
                        const SizedBox(height: 8),
                        Text(
                          message.disclaimer!,
                          style: Theme.of(context).textTheme.bodySmall?.copyWith(
                                fontStyle: FontStyle.italic,
                              ),
                        ),
                      ],
                    ],
                  ),
                ),
              );
            },
          ),
        ),
        if (_modality == AiInputModality.voice)
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16),
            child: Align(
              alignment: Alignment.centerLeft,
              child: Text(
                'Voice input ready',
                style: Theme.of(context).textTheme.labelMedium,
              ),
            ),
          ),
        SafeArea(
          child: Padding(
            padding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
            child: Row(
              children: [
                IconButton(
                  tooltip: _listening ? 'Stop voice input' : 'Voice input',
                  onPressed: _busy ? null : _toggleVoice,
                  icon: Icon(_listening ? Icons.mic : Icons.mic_none),
                  color: _listening ? Theme.of(context).colorScheme.error : null,
                ),
                Expanded(
                  child: TextField(
                    controller: _input,
                    minLines: 1,
                    maxLines: 4,
                    decoration: InputDecoration(
                      hintText: _listening ? 'Listening…' : 'Ask the assistant',
                    ),
                    onSubmitted: (_) => _send(),
                  ),
                ),
                IconButton(
                  onPressed: _busy ? null : _send,
                  icon: _busy
                      ? const SizedBox(
                          width: 20,
                          height: 20,
                          child: CircularProgressIndicator(strokeWidth: 2),
                        )
                      : const Icon(Icons.send),
                ),
              ],
            ),
          ),
        ),
      ],
    );
  }
}

class _SymptomCheckTab extends StatefulWidget {
  const _SymptomCheckTab({required this.onCrisis});

  final ValueChanged<CrisisProtocolResult> onCrisis;

  @override
  State<_SymptomCheckTab> createState() => _SymptomCheckTabState();
}

class _SymptomCheckTabState extends State<_SymptomCheckTab> {
  final _symptomText = TextEditingController();
  final _selected = <String>{};
  late final VoiceInputService _voice;
  StreamSubscription<VoiceInputState>? _voiceSub;
  bool _listening = false;
  bool _busy = false;
  AiInputModality _modality = AiInputModality.text;
  String? _voiceTranscript;
  SymptomCheckResult? _result;
  String? _error;

  static const _suggestions = [
    'Fever',
    'Headache',
    'Cough',
    'Chest pain',
    'Fatigue',
    'Nausea',
  ];

  @override
  void initState() {
    super.initState();
    _voice = context.read<VoiceInputService Function()>()();
    _voiceSub = _voice.states.listen((state) {
      if (!mounted) return;
      setState(() {
        _listening = state.isListening;
        if (state.finalTranscript != null && state.finalTranscript!.isNotEmpty) {
          _voiceTranscript = state.finalTranscript;
          _symptomText.text = state.finalTranscript!;
          _modality = AiInputModality.voice;
        }
      });
    });
  }

  @override
  void dispose() {
    _voiceSub?.cancel();
    unawaited(_voice.dispose());
    _symptomText.dispose();
    super.dispose();
  }

  Future<void> _runCheck() async {
    final text = _symptomText.text.trim();
    if (_selected.isEmpty && text.isEmpty) {
      setState(() => _error = 'Add at least one symptom or description.');
      return;
    }
    setState(() {
      _busy = true;
      _error = null;
      _result = null;
    });
    try {
      final result = await context.read<AiAssistantRepository>().runSymptomCheck(
            symptoms: _selected.toList(),
            symptomText: text.isEmpty ? null : text,
            voiceTranscript: _modality == AiInputModality.voice ? (_voiceTranscript ?? text) : null,
            inputModality: _modality,
          );
      widget.onCrisis(result.crisisProtocol);
      if (!mounted) return;
      setState(() => _result = result);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Text(
            'Describe your symptoms',
            style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700),
          ),
          const SizedBox(height: 8),
          Text(
            'Select common symptoms and optionally add details with text or voice.',
            style: Theme.of(context).textTheme.bodyMedium,
          ),
          const SizedBox(height: 16),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: _suggestions.map((symptom) {
              final selected = _selected.contains(symptom);
              return FilterChip(
                label: Text(symptom),
                selected: selected,
                onSelected: (value) {
                  setState(() {
                    if (value) {
                      _selected.add(symptom);
                    } else {
                      _selected.remove(symptom);
                    }
                  });
                },
              );
            }).toList(),
          ),
          const SizedBox(height: 16),
          TextField(
            controller: _symptomText,
            minLines: 3,
            maxLines: 5,
            decoration: const InputDecoration(
              labelText: 'Additional details',
              alignLabelWithHint: true,
            ),
          ),
          const SizedBox(height: 8),
          Row(
            children: [
              OutlinedButton.icon(
                onPressed: _busy
                    ? null
                    : () async {
                        if (_listening) {
                          await _voice.stopListening();
                        } else {
                          await _voice.startListening();
                        }
                      },
                icon: Icon(_listening ? Icons.mic : Icons.mic_none),
                label: Text(_listening ? 'Listening…' : 'Voice input'),
              ),
              const SizedBox(width: 12),
              if (_modality == AiInputModality.voice)
                Text('Voice modality', style: Theme.of(context).textTheme.labelMedium),
            ],
          ),
          if (_error != null) ...[
            const SizedBox(height: 12),
            Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
          ],
          const SizedBox(height: 16),
          FilledButton(
            onPressed: _busy ? null : _runCheck,
            child: _busy
                ? const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                  )
                : const Text('Check symptoms'),
          ),
          if (_result != null) ...[
            const SizedBox(height: 24),
            Text('Possible conditions', style: Theme.of(context).textTheme.titleMedium),
            const SizedBox(height: 8),
            ..._result!.possibleConditions.map(
              (c) => ListTile(
                contentPadding: EdgeInsets.zero,
                title: Text(c.name),
                subtitle: Text('Confidence ${(c.confidence * 100).round()}%'),
              ),
            ),
            const SizedBox(height: 12),
            Text('Recommended specialists', style: Theme.of(context).textTheme.titleMedium),
            ..._result!.recommendedSpecialists.map(
              (s) => ListTile(
                contentPadding: EdgeInsets.zero,
                title: Text(s.specialty),
                subtitle: Text(s.reason),
              ),
            ),
            const SizedBox(height: 12),
            Text('Doctors on the platform', style: Theme.of(context).textTheme.titleMedium),
            ..._result!.recommendedDoctors.map(
              (d) => Padding(
                padding: const EdgeInsets.only(bottom: 8),
                child: Material(
                  color: Colors.white,
                  borderRadius: BorderRadius.circular(12),
                  child: ListTile(
                    title: Text(d.name),
                    subtitle: Text(
                      '${d.specialty} · ★ ${d.averageRating.toStringAsFixed(1)}'
                      '${d.distanceKilometers == null ? '' : ' · ${d.distanceKilometers!.toStringAsFixed(1)} km'}',
                    ),
                  ),
                ),
              ),
            ),
            const SizedBox(height: 12),
            Text(
              _result!.disclaimer,
              style: Theme.of(context).textTheme.bodySmall?.copyWith(fontStyle: FontStyle.italic),
            ),
          ],
        ],
      ),
    );
  }
}
