import 'dart:async';
import 'dart:convert';

import 'package:signalr_netcore/signalr_client.dart';

import '../core/session/auth_session.dart';
import 'hub_urls.dart';
import 'realtime_models.dart';

abstract class TelemedicineRealtimeClient {
  Stream<SessionDurationTick> get durationTicks;
  Stream<SessionChatMessage> get chatMessages;

  Future<void> joinSession(String appointmentId);
  Future<void> sendChatMessage({required String appointmentId, required String message});
  Future<void> dispose();
}

class DemoTelemedicineRealtimeClient implements TelemedicineRealtimeClient {
  final _durationController = StreamController<SessionDurationTick>.broadcast();
  final _chatController = StreamController<SessionChatMessage>.broadcast();
  Timer? _tickTimer;
  int _seconds = 0;

  @override
  Stream<SessionDurationTick> get durationTicks => _durationController.stream;

  @override
  Stream<SessionChatMessage> get chatMessages => _chatController.stream;

  @override
  Future<void> joinSession(String appointmentId) async {
    _tickTimer?.cancel();
    _seconds = 0;
    _tickTimer = Timer.periodic(const Duration(seconds: 1), (_) {
      _seconds += 1;
      _durationController.add(
        SessionDurationTick(
          appointmentId: appointmentId,
          durationSeconds: _seconds,
          tickAtUtc: DateTime.now().toUtc(),
        ),
      );
      // Simulate a remote clinician/patient message once early in the session.
      if (_seconds == 3) {
        _chatController.add(
          SessionChatMessage(
            appointmentId: appointmentId,
            messageId: 'demo-peer-1',
            senderRole: 'Doctor',
            sentAtUtc: DateTime.now().toUtc(),
            message: 'Hello — can you hear me clearly?',
          ),
        );
      }
    });
  }

  @override
  Future<void> sendChatMessage({
    required String appointmentId,
    required String message,
  }) async {
    _chatController.add(
      SessionChatMessage(
        appointmentId: appointmentId,
        messageId: 'local-${DateTime.now().millisecondsSinceEpoch}',
        senderRole: 'Local',
        sentAtUtc: DateTime.now().toUtc(),
        message: message,
        isLocal: true,
      ),
    );
  }

  @override
  Future<void> dispose() async {
    _tickTimer?.cancel();
    await _durationController.close();
    await _chatController.close();
  }
}

class SignalRTelemedicineRealtimeClient implements TelemedicineRealtimeClient {
  SignalRTelemedicineRealtimeClient({required AuthSession session}) : _session = session;

  final AuthSession _session;
  HubConnection? _hub;
  final _durationController = StreamController<SessionDurationTick>.broadcast();
  final _chatController = StreamController<SessionChatMessage>.broadcast();

  @override
  Stream<SessionDurationTick> get durationTicks => _durationController.stream;

  @override
  Stream<SessionChatMessage> get chatMessages => _chatController.stream;

  Future<HubConnection> _ensureConnected() async {
    final existing = _hub;
    if (existing != null && existing.state == HubConnectionState.Connected) {
      return existing;
    }

    final hub = HubConnectionBuilder()
        .withUrl(
          HubUrls.telemedicine(_session),
          options: HttpConnectionOptions(
            accessTokenFactory: () async => _session.accessToken ?? '',
          ),
        )
        .withAutomaticReconnect()
        .build();

    hub.on('DurationTick', (args) {
      final map = _asMap(args);
      if (map == null) return;
      _durationController.add(
        SessionDurationTick(
          appointmentId: map['appointmentId']?.toString() ?? '',
          durationSeconds: (map['durationSeconds'] as num?)?.toInt() ?? 0,
          tickAtUtc: DateTime.tryParse(map['tickAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
        ),
      );
    });

    hub.on('ChatMessageReceived', (args) {
      final map = _asMap(args);
      if (map == null) return;
      _chatController.add(
        SessionChatMessage(
          appointmentId: map['appointmentId']?.toString() ?? '',
          messageId: map['messageId']?.toString() ?? '',
          senderRole: map['senderRole']?.toString() ?? 'Unknown',
          sentAtUtc: DateTime.tryParse(map['sentAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
          message: map['message']?.toString() ?? '',
        ),
      );
    });

    await hub.start();
    _hub = hub;
    return hub;
  }

  @override
  Future<void> joinSession(String appointmentId) async {
    final hub = await _ensureConnected();
    await hub.invoke('JoinSession', args: <Object>[appointmentId]);
  }

  @override
  Future<void> sendChatMessage({
    required String appointmentId,
    required String message,
  }) async {
    final hub = await _ensureConnected();
    final result = await hub.invoke('SendChatMessage', args: <Object>[appointmentId, message]);
    final map = result is Map
        ? Map<String, dynamic>.from(result)
        : (result is String ? jsonDecode(result) as Map<String, dynamic>? : null);
    if (map != null) {
      _chatController.add(
        SessionChatMessage(
          appointmentId: map['appointmentId']?.toString() ?? appointmentId,
          messageId: map['messageId']?.toString() ?? '',
          senderRole: map['senderRole']?.toString() ?? 'Local',
          sentAtUtc: DateTime.tryParse(map['sentAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
          message: map['message']?.toString() ?? message,
          isLocal: true,
        ),
      );
    }
  }

  @override
  Future<void> dispose() async {
    await _hub?.stop();
    _hub = null;
    await _durationController.close();
    await _chatController.close();
  }

  Map<String, dynamic>? _asMap(List<Object?>? args) {
    if (args == null || args.isEmpty) return null;
    final first = args.first;
    if (first is Map) return Map<String, dynamic>.from(first);
    if (first is String) {
      final decoded = jsonDecode(first);
      if (decoded is Map) return Map<String, dynamic>.from(decoded);
    }
    return null;
  }
}
