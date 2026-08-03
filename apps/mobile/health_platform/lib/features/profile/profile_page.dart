import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/patient_repository.dart';

class ProfilePage extends StatefulWidget {
  const ProfilePage({super.key});

  @override
  State<ProfilePage> createState() => _ProfilePageState();
}

class _ProfilePageState extends State<ProfilePage> {
  final _name = TextEditingController();
  final _bloodType = TextEditingController();
  final _allergies = TextEditingController();
  final _conditions = TextEditingController();
  bool _loading = true;
  bool _saving = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    try {
      final profile = await context.read<PatientRepository>().getProfile();
      _name.text = profile.fullName;
      _bloodType.text = profile.bloodType ?? '';
      _allergies.text = profile.knownAllergies.join(', ');
      _conditions.text = profile.chronicConditions.join(', ');
    } catch (e) {
      _error = e.toString();
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _save() async {
    setState(() {
      _saving = true;
      _error = null;
    });
    try {
      await context.read<PatientRepository>().updateProfile(
            fullName: _name.text.trim(),
            bloodType: _bloodType.text.trim().isEmpty ? null : _bloodType.text.trim(),
            knownAllergies: _allergies.text
                .split(',')
                .map((e) => e.trim())
                .where((e) => e.isNotEmpty)
                .toList(),
            chronicConditions: _conditions.text
                .split(',')
                .map((e) => e.trim())
                .where((e) => e.isNotEmpty)
                .toList(),
          );
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Profile updated')));
      }
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  @override
  void dispose() {
    _name.dispose();
    _bloodType.dispose();
    _allergies.dispose();
    _conditions.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Profile')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(20),
              children: [
                TextField(controller: _name, decoration: const InputDecoration(labelText: 'Full name')),
                const SizedBox(height: 12),
                TextField(controller: _bloodType, decoration: const InputDecoration(labelText: 'Blood type')),
                const SizedBox(height: 12),
                TextField(
                  controller: _allergies,
                  decoration: const InputDecoration(labelText: 'Known allergies (comma-separated)'),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: _conditions,
                  decoration: const InputDecoration(labelText: 'Chronic conditions (comma-separated)'),
                ),
                if (_error != null) ...[
                  const SizedBox(height: 12),
                  Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
                ],
                const SizedBox(height: 24),
                FilledButton(onPressed: _saving ? null : _save, child: Text(_saving ? 'Saving…' : 'Save')),
              ],
            ),
    );
  }
}
