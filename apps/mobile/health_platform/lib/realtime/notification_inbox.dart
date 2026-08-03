import 'dart:async';

import 'package:flutter/foundation.dart';

import 'notification_realtime_client.dart';
import 'realtime_models.dart';

class NotificationInbox extends ChangeNotifier {
  NotificationInbox({required NotificationRealtimeClient client}) : _client = client;

  final NotificationRealtimeClient _client;
  final _items = <InAppNotification>[];
  StreamSubscription<InAppNotification>? _subscription;
  var _started = false;

  List<InAppNotification> get items => List.unmodifiable(_items);
  int get unreadCount => _items.length;

  Future<void> start() async {
    if (_started) return;
    _started = true;
    _subscription = _client.notifications.listen((notification) {
      _items.insert(0, notification);
      if (_items.length > 50) {
        _items.removeRange(50, _items.length);
      }
      notifyListeners();
    });
    await _client.start();
  }

  void clear() {
    _items.clear();
    notifyListeners();
  }

  @override
  void dispose() {
    _subscription?.cancel();
    unawaited(_client.dispose());
    super.dispose();
  }
}
