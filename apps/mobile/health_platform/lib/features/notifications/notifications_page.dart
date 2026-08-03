import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../realtime/notification_inbox.dart';
import '../../realtime/realtime_models.dart';

class NotificationsPage extends StatelessWidget {
  const NotificationsPage({super.key});

  @override
  Widget build(BuildContext context) {
    final inbox = context.watch<NotificationInbox>();
    return Scaffold(
      appBar: AppBar(
        title: const Text('Notifications'),
        actions: [
          if (inbox.items.isNotEmpty)
            TextButton(
              onPressed: inbox.clear,
              child: const Text('Clear', style: TextStyle(color: Colors.white)),
            ),
        ],
      ),
      body: inbox.items.isEmpty
          ? const Center(child: Text('No real-time notifications yet.'))
          : ListView.separated(
              padding: const EdgeInsets.all(16),
              itemCount: inbox.items.length,
              separatorBuilder: (_, _) => const SizedBox(height: 8),
              itemBuilder: (context, index) {
                final item = inbox.items[index];
                return _NotificationTile(item: item);
              },
            ),
    );
  }
}

class NotificationBellButton extends StatelessWidget {
  const NotificationBellButton({super.key});

  @override
  Widget build(BuildContext context) {
    final count = context.watch<NotificationInbox>().unreadCount;
    return IconButton(
      tooltip: 'Notifications',
      onPressed: () {
        Navigator.of(context).push(MaterialPageRoute(builder: (_) => const NotificationsPage()));
      },
      icon: Badge(
        isLabelVisible: count > 0,
        label: Text('$count'),
        child: const Icon(Icons.notifications_outlined),
      ),
    );
  }
}

class _NotificationTile extends StatelessWidget {
  const _NotificationTile({required this.item});

  final InAppNotification item;

  @override
  Widget build(BuildContext context) {
    return Material(
      color: Colors.white,
      borderRadius: BorderRadius.circular(12),
      child: ListTile(
        title: Text(item.title),
        subtitle: Text(
          '${item.body}\n${item.eventType} · ${DateFormat.MMMd().add_jm().format(item.deliveredAtUtc.toLocal())}',
        ),
        isThreeLine: true,
        leading: Icon(
          item.criticality.toLowerCase() == 'critical' ? Icons.priority_high : Icons.notifications,
          color: Theme.of(context).colorScheme.primary,
        ),
      ),
    );
  }
}
