import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class TelemedicineSessionPage extends StatefulWidget {
  const TelemedicineSessionPage({super.key, required this.appointment});

  final PatientAppointment appointment;

  @override
  State<TelemedicineSessionPage> createState() => _TelemedicineSessionPageState();
}

class _TelemedicineSessionPageState extends State<TelemedicineSessionPage> {
  TelemedicineJoinResult? _session;
  final _chat = TextEditingController();
  final _messages = <String>[];
  String _mode = 'Video';
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _join();
  }

  Future<void> _join() async {
    try {
      final session = await context.read<PatientRepository>().joinTelemedicine(
            widget.appointment.appointmentId,
            mode: _mode,
          );
      setState(() => _session = session);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  void dispose() {
    _chat.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Session'),
        actions: [
          PopupMenuButton<String>(
            initialValue: _mode,
            onSelected: (value) async {
              setState(() {
                _mode = value;
                _loading = true;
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
                            'Connected · ${_session?.mode ?? _mode}',
                            style: const TextStyle(color: Colors.white, fontWeight: FontWeight.w600),
                          ),
                          const SizedBox(height: 4),
                          Text(
                            'Channel ${_session?.channelName ?? '-'}',
                            style: const TextStyle(color: Colors.white70),
                          ),
                          const SizedBox(height: 8),
                          Text(
                            'RTC token ready (SDK wiring in production build)',
                            style: const TextStyle(color: Colors.white60, fontSize: 12),
                            textAlign: TextAlign.center,
                          ),
                        ],
                      ),
                    ),
                    Expanded(
                      child: ListView.builder(
                        padding: const EdgeInsets.all(16),
                        itemCount: _messages.length,
                        itemBuilder: (context, index) => Align(
                          alignment: Alignment.centerRight,
                          child: Container(
                            margin: const EdgeInsets.only(bottom: 8),
                            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                            decoration: BoxDecoration(
                              color: Theme.of(context).colorScheme.primary.withValues(alpha: 0.12),
                              borderRadius: BorderRadius.circular(12),
                            ),
                            child: Text(_messages[index]),
                          ),
                        ),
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
                              ),
                            ),
                            IconButton(
                              onPressed: () {
                                final text = _chat.text.trim();
                                if (text.isEmpty) return;
                                setState(() {
                                  _messages.add(text);
                                  _chat.clear();
                                });
                              },
                              icon: const Icon(Icons.send),
                            ),
                          ],
                        ),
                      ),
                    ),
                  ],
                ),
    );
  }
}
