import 'dart:async';

import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';
import '../../realtime/realtime_models.dart';
import '../../realtime/telemedicine_realtime_client.dart';

class DoctorTelemedicineSessionPage extends StatefulWidget {
  const DoctorTelemedicineSessionPage({super.key, required this.appointment});

  final DoctorAppointment appointment;

  @override
  State<DoctorTelemedicineSessionPage> createState() => _DoctorTelemedicineSessionPageState();
}

class _DoctorTelemedicineSessionPageState extends State<DoctorTelemedicineSessionPage> {
  DoctorTelemedicineSession? _session;
  late final TelemedicineRealtimeClient _realtime;
  StreamSubscription<SessionDurationTick>? _durationSub;
  StreamSubscription<SessionChatMessage>? _chatSub;
  final _chat = TextEditingController();
  final _messages = <SessionChatMessage>[];
  String _mode = 'Video';
  String _durationLabel = '00:00';
  bool _loading = true;
  bool _busy = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _realtime = context.read<TelemedicineRealtimeClient Function()>()();
    _join();
  }

  Future<void> _join() async {
    try {
      final session = await context.read<DoctorRepository>().joinTelemedicine(
            widget.appointment.appointmentId,
            mode: _mode,
          );
      _durationSub?.cancel();
      _chatSub?.cancel();
      _durationSub = _realtime.durationTicks.listen((tick) {
        if (!mounted) return;
        setState(() => _durationLabel = tick.formatted);
      });
      _chatSub = _realtime.chatMessages.listen((message) {
        if (!mounted) return;
        setState(() => _messages.add(message));
      });
      await _realtime.joinSession(widget.appointment.appointmentId);
      setState(() => _session = session);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _sendChat() async {
    final text = _chat.text.trim();
    if (text.isEmpty) return;
    _chat.clear();
    await _realtime.sendChatMessage(
      appointmentId: widget.appointment.appointmentId,
      message: text,
    );
  }

  Future<void> _enableRecording() async {
    setState(() => _busy = true);
    try {
      final session = await context.read<DoctorRepository>().enableRecording(
            widget.appointment.appointmentId,
          );
      setState(() => _session = session);
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Recording enabled (patient consent already granted).')),
      );
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _end() async {
    setState(() => _busy = true);
    try {
      await context.read<DoctorRepository>().endTelemedicine(widget.appointment.appointmentId);
      if (!mounted) return;
      Navigator.of(context).pop();
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
      setState(() => _busy = false);
    }
  }

  @override
  void dispose() {
    _durationSub?.cancel();
    _chatSub?.cancel();
    unawaited(_realtime.dispose());
    _chat.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final session = _session;
    return Scaffold(
      appBar: AppBar(
        title: Text('${widget.appointment.patientName} · $_durationLabel'),
        actions: [
          PopupMenuButton<String>(
            initialValue: _mode,
            onSelected: (value) async {
              setState(() {
                _mode = value;
                _loading = true;
                _error = null;
                _messages.clear();
                _durationLabel = '00:00';
              });
              await _join();
            },
            itemBuilder: (_) => const [
              PopupMenuItem(value: 'Video', child: Text('Video')),
              PopupMenuItem(value: 'Audio', child: Text('Audio')),
              PopupMenuItem(value: 'Chat', child: Text('Chat')),
            ],
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : Column(
                  children: [
                    Container(
                      width: double.infinity,
                      color: const Color(0xFF0B3D2E),
                      padding: const EdgeInsets.all(24),
                      child: Column(
                        children: [
                          Icon(
                            _mode == 'Audio' ? Icons.call : Icons.videocam,
                            color: Colors.white,
                            size: 48,
                          ),
                          const SizedBox(height: 12),
                          Text(
                            'Doctor connected · ${session?.mode ?? _mode}',
                            style: const TextStyle(color: Colors.white, fontWeight: FontWeight.w600),
                          ),
                          const SizedBox(height: 4),
                          Text(
                            'Duration $_durationLabel',
                            style: const TextStyle(color: Colors.white, fontSize: 20, fontWeight: FontWeight.w700),
                          ),
                          const SizedBox(height: 8),
                          Text(
                            session?.recordingEnabled == true
                                ? 'Recording on'
                                : session?.recordingConsent == true
                                    ? 'Patient consented — recording available'
                                    : 'Recording blocked until patient consents',
                            style: const TextStyle(color: Colors.white60, fontSize: 12),
                            textAlign: TextAlign.center,
                          ),
                          const SizedBox(height: 16),
                          Wrap(
                            spacing: 8,
                            runSpacing: 8,
                            alignment: WrapAlignment.center,
                            children: [
                              if (session?.recordingConsent == true && session?.recordingEnabled != true)
                                FilledButton(
                                  onPressed: _busy ? null : _enableRecording,
                                  child: const Text('Enable recording'),
                                ),
                              OutlinedButton(
                                style: OutlinedButton.styleFrom(foregroundColor: Colors.white),
                                onPressed: _busy ? null : _end,
                                child: const Text('End session'),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ),
                    Expanded(
                      child: ListView.builder(
                        padding: const EdgeInsets.all(16),
                        itemCount: _messages.length,
                        itemBuilder: (context, index) {
                          final message = _messages[index];
                          final isLocal = message.isLocal || message.senderRole == 'Local';
                          return Align(
                            alignment: isLocal ? Alignment.centerRight : Alignment.centerLeft,
                            child: Container(
                              margin: const EdgeInsets.only(bottom: 8),
                              padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                              decoration: BoxDecoration(
                                color: isLocal
                                    ? Theme.of(context).colorScheme.primary.withValues(alpha: 0.12)
                                    : Colors.white,
                                borderRadius: BorderRadius.circular(12),
                              ),
                              child: Text(message.message),
                            ),
                          );
                        },
                      ),
                    ),
                    SafeArea(
                      child: Padding(
                        padding: const EdgeInsets.all(12),
                        child: Row(
                          children: [
                            Expanded(
                              child: TextField(
                                controller: _chat,
                                decoration: const InputDecoration(hintText: 'In-session chat'),
                                onSubmitted: (_) => _sendChat(),
                              ),
                            ),
                            IconButton(onPressed: _sendChat, icon: const Icon(Icons.send)),
                          ],
                        ),
                      ),
                    ),
                  ],
                ),
    );
  }
}
