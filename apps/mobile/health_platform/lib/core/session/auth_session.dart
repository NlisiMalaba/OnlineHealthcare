import 'package:flutter/foundation.dart';
import 'package:shared_preferences/shared_preferences.dart';

enum AppRole { patient, doctor }

class AuthSession extends ChangeNotifier {
  static const _tokenKey = 'hp_access_token';
  static const _nameKey = 'hp_display_name';
  static const _roleKey = 'hp_role';
  static const _mfaChallengeKey = 'hp_mfa_challenge';

  String? _accessToken;
  String? _displayName;
  AppRole _role = AppRole.patient;
  String? _pendingMfaChallengeToken;

  String? get accessToken => _accessToken;
  String? get displayName => _displayName;
  AppRole get role => _role;
  String? get pendingMfaChallengeToken => _pendingMfaChallengeToken;
  bool get isAuthenticated => _accessToken != null && _accessToken!.isNotEmpty;
  bool get requiresMfa =>
      !isAuthenticated &&
      _pendingMfaChallengeToken != null &&
      _pendingMfaChallengeToken!.isNotEmpty;

  Future<void> restore() async {
    final prefs = await SharedPreferences.getInstance();
    _accessToken = prefs.getString(_tokenKey);
    _displayName = prefs.getString(_nameKey);
    final roleName = prefs.getString(_roleKey);
    _role = roleName == AppRole.doctor.name ? AppRole.doctor : AppRole.patient;
    _pendingMfaChallengeToken = null;
    notifyListeners();
  }

  Future<void> signIn({
    required String accessToken,
    required String displayName,
    AppRole role = AppRole.patient,
  }) async {
    _accessToken = accessToken;
    _displayName = displayName;
    _role = role;
    _pendingMfaChallengeToken = null;
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_tokenKey, accessToken);
    await prefs.setString(_nameKey, displayName);
    await prefs.setString(_roleKey, role.name);
    await prefs.remove(_mfaChallengeKey);
    notifyListeners();
  }

  void beginMfaChallenge({
    required String challengeToken,
    required AppRole role,
    required String displayName,
  }) {
    _accessToken = null;
    _pendingMfaChallengeToken = challengeToken;
    _role = role;
    _displayName = displayName;
    notifyListeners();
  }

  Future<void> signOut() async {
    _accessToken = null;
    _displayName = null;
    _role = AppRole.patient;
    _pendingMfaChallengeToken = null;
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove(_tokenKey);
    await prefs.remove(_nameKey);
    await prefs.remove(_roleKey);
    await prefs.remove(_mfaChallengeKey);
    notifyListeners();
  }
}
