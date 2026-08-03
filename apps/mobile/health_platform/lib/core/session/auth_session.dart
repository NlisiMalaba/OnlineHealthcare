import 'package:flutter/foundation.dart';
import 'package:shared_preferences/shared_preferences.dart';

class AuthSession extends ChangeNotifier {
  static const _tokenKey = 'hp_access_token';
  static const _nameKey = 'hp_display_name';

  String? _accessToken;
  String? _displayName;

  String? get accessToken => _accessToken;
  String? get displayName => _displayName;
  bool get isAuthenticated => _accessToken != null && _accessToken!.isNotEmpty;

  Future<void> restore() async {
    final prefs = await SharedPreferences.getInstance();
    _accessToken = prefs.getString(_tokenKey);
    _displayName = prefs.getString(_nameKey);
    notifyListeners();
  }

  Future<void> signIn({required String accessToken, required String displayName}) async {
    _accessToken = accessToken;
    _displayName = displayName;
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_tokenKey, accessToken);
    await prefs.setString(_nameKey, displayName);
    notifyListeners();
  }

  Future<void> signOut() async {
    _accessToken = null;
    _displayName = null;
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove(_tokenKey);
    await prefs.remove(_nameKey);
    notifyListeners();
  }
}
