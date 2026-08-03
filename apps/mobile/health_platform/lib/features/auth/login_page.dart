import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/session/auth_session.dart';
import '../../data/doctor_repository.dart';
import '../../data/patient_repository.dart';
import 'register_page.dart';

class LoginPage extends StatefulWidget {
  const LoginPage({super.key});

  @override
  State<LoginPage> createState() => _LoginPageState();
}

class _LoginPageState extends State<LoginPage> {
  final _email = TextEditingController(text: 'tendai@example.com');
  final _password = TextEditingController(text: 'Password1!');
  final _mfaCode = TextEditingController();
  AppRole _role = AppRole.patient;
  bool _busy = false;
  bool _awaitingMfa = false;
  String? _mfaChallengeToken;
  String? _error;

  @override
  void dispose() {
    _email.dispose();
    _password.dispose();
    _mfaCode.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    setState(() {
      _busy = true;
      _error = null;
    });
    try {
      if (_role == AppRole.patient) {
        await context.read<PatientRepository>().login(
              email: _email.text.trim(),
              password: _password.text,
            );
        return;
      }

      if (_awaitingMfa) {
        final challenge = _mfaChallengeToken ??
            context.read<AuthSession>().pendingMfaChallengeToken;
        if (challenge == null || challenge.isEmpty) {
          throw StateError('MFA challenge is missing. Sign in again.');
        }
        await context.read<DoctorRepository>().completeMfa(
              mfaChallengeToken: challenge,
              twoFactorCode: _mfaCode.text.trim(),
            );
        setState(() {
          _awaitingMfa = false;
          _mfaChallengeToken = null;
        });
        return;
      }

      final outcome = await context.read<DoctorRepository>().login(
            email: _email.text.trim(),
            password: _password.text,
          );

      if (outcome.requiresMfa) {
        if (!mounted) return;
        context.read<AuthSession>().beginMfaChallenge(
              challengeToken: outcome.mfaChallengeToken!,
              role: AppRole.doctor,
              displayName: outcome.displayName,
            );
        setState(() {
          _awaitingMfa = true;
          _mfaChallengeToken = outcome.mfaChallengeToken;
        });
      }
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  void _onRoleChanged(AppRole role) {
    setState(() {
      _role = role;
      _awaitingMfa = false;
      _mfaChallengeToken = null;
      _error = null;
      _mfaCode.clear();
      if (role == AppRole.doctor) {
        _email.text = 'doctor@example.com';
      } else {
        _email.text = 'tendai@example.com';
      }
    });
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.all(24),
          children: [
            const SizedBox(height: 32),
            Text(
              'Health Platform',
              style: theme.textTheme.headlineMedium?.copyWith(fontWeight: FontWeight.w700),
            ),
            const SizedBox(height: 8),
            Text(
              _role == AppRole.doctor
                  ? 'Doctor workspace — appointments, queue, and care tools'
                  : 'Care from anywhere in Zimbabwe',
              style: theme.textTheme.bodyLarge?.copyWith(color: theme.colorScheme.onSurfaceVariant),
            ),
            const SizedBox(height: 24),
            SegmentedButton<AppRole>(
              segments: const [
                ButtonSegment(value: AppRole.patient, label: Text('Patient'), icon: Icon(Icons.person_outline)),
                ButtonSegment(value: AppRole.doctor, label: Text('Doctor'), icon: Icon(Icons.medical_services_outlined)),
              ],
              selected: {_role},
              onSelectionChanged: (values) => _onRoleChanged(values.first),
            ),
            const SizedBox(height: 24),
            if (!_awaitingMfa) ...[
              TextField(
                controller: _email,
                keyboardType: TextInputType.emailAddress,
                decoration: const InputDecoration(labelText: 'Email'),
              ),
              const SizedBox(height: 12),
              TextField(
                controller: _password,
                obscureText: true,
                decoration: const InputDecoration(labelText: 'Password'),
              ),
            ] else ...[
              Text(
                'Enter the MFA code from your authenticator app.',
                style: theme.textTheme.bodyMedium,
              ),
              const SizedBox(height: 12),
              TextField(
                controller: _mfaCode,
                keyboardType: TextInputType.number,
                decoration: const InputDecoration(labelText: 'MFA code'),
              ),
            ],
            if (_error != null) ...[
              const SizedBox(height: 12),
              Text(_error!, style: TextStyle(color: theme.colorScheme.error)),
            ],
            const SizedBox(height: 24),
            FilledButton(
              onPressed: _busy ? null : _submit,
              child: _busy
                  ? const SizedBox(
                      height: 20,
                      width: 20,
                      child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                    )
                  : Text(_awaitingMfa ? 'Verify MFA' : 'Sign in'),
            ),
            if (_awaitingMfa) ...[
              const SizedBox(height: 8),
              TextButton(
                onPressed: _busy
                    ? null
                    : () => setState(() {
                          _awaitingMfa = false;
                          _mfaChallengeToken = null;
                          _mfaCode.clear();
                        }),
                child: const Text('Back to password'),
              ),
            ],
            if (_role == AppRole.patient && !_awaitingMfa) ...[
              const SizedBox(height: 12),
              TextButton(
                onPressed: () {
                  Navigator.of(context).push(MaterialPageRoute(builder: (_) => const RegisterPage()));
                },
                child: const Text('Create patient account'),
              ),
            ],
            const SizedBox(height: 8),
            Text(
              _role == AppRole.doctor
                  ? 'Demo: any password works. Use an email containing "mfa" to practice MFA.'
                  : 'Demo mode accepts any email/password.',
              style: theme.textTheme.bodySmall,
              textAlign: TextAlign.center,
            ),
          ],
        ),
      ),
    );
  }
}
