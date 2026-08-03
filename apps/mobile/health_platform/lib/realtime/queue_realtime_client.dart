import 'dart:async';
import 'dart:convert';

import 'package:signalr_netcore/signalr_client.dart';

import '../core/session/auth_session.dart';
import 'hub_urls.dart';
import 'realtime_models.dart';

abstract class QueueRealtimeClient {
  Stream<QueuePositionUpdate> get positionUpdates;

  Future<void> joinQueueEntry(String queueEntryId);
  Future<void> dispose();
}

class DemoQueueRealtimeClient implements QueueRealtimeClient {
  final _controller = StreamController<QueuePositionUpdate>.broadcast();
  Timer? _timer;
  int _position = 4;
  String? _queueEntryId;
  String? _appointmentId;

  @override
  Stream<QueuePositionUpdate> get positionUpdates => _controller.stream;

  @override
  Future<void> joinQueueEntry(String queueEntryId) async {
    _timer?.cancel();
    _queueEntryId = queueEntryId;
    _appointmentId ??= 'demo-appt';
    _position = 4;
    _emit();
    // Requirement: updates at least every 2 minutes — demo uses a faster cadence.
    _timer = Timer.periodic(const Duration(seconds: 8), (_) {
      if (_position > 1) {
        _position -= 1;
      }
      _emit();
    });
  }

  void bindAppointment(String appointmentId) => _appointmentId = appointmentId;

  void _emit() {
    final entryId = _queueEntryId;
    if (entryId == null) return;
    _controller.add(
      QueuePositionUpdate(
        queueEntryId: entryId,
        appointmentId: _appointmentId ?? 'demo-appt',
        queuePosition: _position,
        estimatedWaitMinutes: (_position - 1) * 25,
        updatedAtUtc: DateTime.now().toUtc(),
      ),
    );
  }

  @override
  Future<void> dispose() async {
    _timer?.cancel();
    await _controller.close();
  }
}

class SignalRQueueRealtimeClient implements QueueRealtimeClient {
  SignalRQueueRealtimeClient({required AuthSession session}) : _session = session;

  final AuthSession _session;
  HubConnection? _hub;
  final _controller = StreamController<QueuePositionUpdate>.broadcast();

  @override
  Stream<QueuePositionUpdate> get positionUpdates => _controller.stream;

  Future<HubConnection> _ensureConnected() async {
    final existing = _hub;
    if (existing != null && existing.state == HubConnectionState.Connected) {
      return existing;
    }

    final hub = HubConnectionBuilder()
        .withUrl(
          HubUrls.queue(_session),
          options: HttpConnectionOptions(
            accessTokenFactory: () async => _session.accessToken ?? '',
          ),
        )
        .withAutomaticReconnect()
        .build();

    hub.on('positionUpdated', (args) {
      final map = _asMap(args);
      if (map == null) return;
      _controller.add(
        QueuePositionUpdate(
          queueEntryId: map['queueEntryId']?.toString() ?? '',
          appointmentId: map['appointmentId']?.toString() ?? '',
          queuePosition: (map['queuePosition'] as num?)?.toInt() ?? 0,
          estimatedWaitMinutes: (map['estimatedWaitMinutes'] as num?)?.toInt() ?? 0,
          updatedAtUtc:
              DateTime.tryParse(map['updatedAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
        ),
      );
    });

    await hub.start();
    _hub = hub;
    return hub;
  }

  @override
  Future<void> joinQueueEntry(String queueEntryId) async {
    final hub = await _ensureConnected();
    await hub.invoke('JoinQueueEntryAsync', args: <Object>[queueEntryId]);
  }

  @override
  Future<void> dispose() async {
    await _hub?.stop();
    _hub = null;
    await _controller.close();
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
