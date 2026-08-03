import '../core/app_config.dart';
import '../core/session/auth_session.dart';

class HubUrls {
  static String telemedicine(AuthSession session) => _hub('/hubs/telemedicine');
  static String queue(AuthSession session) => _hub('/hubs/queue');
  static String notifications(AuthSession session) => _hub('/hubs/notifications');

  static String _hub(String path) => '${AppConfig.apiBaseUrl}$path';
}
