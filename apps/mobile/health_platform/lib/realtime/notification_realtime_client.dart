import 'dart:async';
import 'dart:convert';

import 'package:signalr_netcore/signalr_client.dart';

import '../core/session/auth_session.dart';
import 'hub_urls.dart';
import 'realtime_models.dart';

abstract class NotificationRealtimeClient {
  Stream<InAppNotification> get notifications;

  Future<void> start();
  Future<void> dispose();
}

class DemoNotificationRealtimeClient implements NotificationRealtimeClient {
  final _controller = StreamController<InAppNotification>.broadcast();
  Timer? _timer;
  var _started = false;

  @override
  Stream<InAppNotification> get notifications => _controller.stream;

  @override
  Future<void> start() async {
    if (_started) return;
    _started = true;
    _controller.add(
      InAppNotification(
        notificationId: 'demo-n-1',
        eventType: 'AppointmentConfirmed',
        title: 'Appointment confirmed',
        body: 'Your visit with Dr. Chipo Ncube is confirmed.',
        criticality: 'Standard',
        deliveredAtUtc: DateTime.now().toUtc(),
      ),
    );
    _timer = Timer.periodic(const Duration(seconds: 45), (_) {
      _controller.add(
        InAppNotification(
          notificationId: 'demo-n-${DateTime.now().millisecondsSinceEpoch}',
          eventType: 'QueuePositionReminder',
          title: 'You are nearly next',
          body: 'Your clinic queue position is now 2. Please proceed to reception.',
          criticality: 'Standard',
          deliveredAtUtc: DateTime.now().toUtc(),
        ),
      );
    });
  }

  @override
  Future<void> dispose() async {
    _timer?.cancel();
    await _controller.close();
  }
}

class SignalRNotificationRealtimeClient implements NotificationRealtimeClient {
  SignalRNotificationRealtimeClient({required AuthSession session}) : _session = session;

  final AuthSession _session;
  HubConnection? _hub;
  final _controller = StreamController<InAppNotification>.broadcast();

  @override
  Stream<InAppNotification> get notifications => _controller.stream;

  @override
  Future<void> start() async {
    if (_hub != null && _hub!.state == HubConnectionState.Connected) {
      return;
    }

    final hub = HubConnectionBuilder()
        .withUrl(
          HubUrls.notifications(_session),
          options: HttpConnectionOptions(
            accessTokenFactory: () async => _session.accessToken ?? '',
          ),
        )
        .withAutomaticReconnect()
        .build();

    hub.on('notificationReceived', (args) {
      final map = _asMap(args);
      if (map == null) return;
      final dataRaw = map['data'];
      final data = <String, String>{};
      if (dataRaw is Map) {
        dataRaw.forEach((key, value) {
          data[key.toString()] = value?.toString() ?? '';
        });
      }
      _controller.add(
        InAppNotification(
          notificationId: map['notificationId']?.toString() ?? '',
          eventType: map['eventType']?.toString() ?? '',
          title: map['title']?.toString() ?? '',
          body: map['body']?.toString() ?? '',
          criticality: map['criticality']?.toString() ?? 'Standard',
          deliveredAtUtc:
              DateTime.tryParse(map['deliveredAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
          data: data,
        ),
      );
    });

    await hub.start();
    _hub = hub;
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
