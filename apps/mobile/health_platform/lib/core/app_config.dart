/// Runtime configuration for the patient Flutter client.
class AppConfig {
  /// When true, screens use in-memory demo data (no live API required).
  /// Set to false and provide [apiBaseUrl] to call HealthPlatform.API.
  static const bool useDemoData = true;

  static const String apiBaseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://localhost:5080',
  );

  /// Demo default location — Harare CBD.
  static const double defaultLatitude = -17.8252;
  static const double defaultLongitude = 31.0335;
}
