import 'dart:async';

/// Captures voice input as a transcript for AI assistant flows (Req 14.5).
/// Demo mode simulates listening; production builds can swap in on-device STT.
abstract class VoiceInputService {
  Stream<VoiceInputState> get states;
  Future<void> startListening({String? demoPrompt});
  Future<void> stopListening();
  Future<void> dispose();
}

class VoiceInputState {
  const VoiceInputState({
    required this.isListening,
    this.partialTranscript = '',
    this.finalTranscript,
    this.error,
  });

  final bool isListening;
  final String partialTranscript;
  final String? finalTranscript;
  final String? error;
}

class DemoVoiceInputService implements VoiceInputService {
  final _controller = StreamController<VoiceInputState>.broadcast();
  Timer? _timer;

  @override
  Stream<VoiceInputState> get states => _controller.stream;

  @override
  Future<void> startListening({String? demoPrompt}) async {
    _timer?.cancel();
    _controller.add(const VoiceInputState(isListening: true, partialTranscript: 'Listening…'));
    _timer = Timer(const Duration(milliseconds: 1200), () {
      final transcript = demoPrompt ??
          'I have had a fever and mild headache for two days.';
      _controller.add(
        VoiceInputState(
          isListening: false,
          partialTranscript: transcript,
          finalTranscript: transcript,
        ),
      );
    });
  }

  @override
  Future<void> stopListening() async {
    _timer?.cancel();
    _controller.add(const VoiceInputState(isListening: false));
  }

  @override
  Future<void> dispose() async {
    _timer?.cancel();
    await _controller.close();
  }
}
