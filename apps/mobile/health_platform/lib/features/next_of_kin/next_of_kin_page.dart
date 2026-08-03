import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class NextOfKinPage extends StatefulWidget {
  const NextOfKinPage({super.key});

  @override
  State<NextOfKinPage> createState() => _NextOfKinPageState();
}

class _NextOfKinPageState extends State<NextOfKinPage> {
  late Future<List<NextOfKinContact>> _future;

  @override
  void initState() {
    super.initState();
    _future = context.read<PatientRepository>().listNextOfKin();
  }

  void _reload() {
    setState(() {
      _future = context.read<PatientRepository>().listNextOfKin();
    });
  }

  Future<void> _addContact() async {
    final name = TextEditingController();
    final relationship = TextEditingController(text: 'Family');
    final phone = TextEditingController();
    final ok = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Add next of kin'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(controller: name, decoration: const InputDecoration(labelText: 'Full name')),
            TextField(controller: relationship, decoration: const InputDecoration(labelText: 'Relationship')),
            TextField(controller: phone, decoration: const InputDecoration(labelText: 'Phone')),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
          FilledButton(onPressed: () => Navigator.pop(context, true), child: const Text('Add')),
        ],
      ),
    );
    if (ok != true || !mounted) return;
    try {
      await context.read<PatientRepository>().addNextOfKin(
            fullName: name.text.trim(),
            relationship: relationship.text.trim(),
            phoneNumber: phone.text.trim(),
          );
      _reload();
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$e')));
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Next of kin'),
        actions: [IconButton(onPressed: _addContact, icon: const Icon(Icons.add))],
      ),
      body: FutureBuilder<List<NextOfKinContact>>(
        future: _future,
        builder: (context, snapshot) {
          if (!snapshot.hasData) {
            return const Center(child: CircularProgressIndicator());
          }
          final contacts = snapshot.data!;
          if (contacts.isEmpty) {
            return const Center(child: Text('No emergency contacts yet.'));
          }
          return ListView.separated(
            padding: const EdgeInsets.all(16),
            itemCount: contacts.length,
            separatorBuilder: (context, index) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final contact = contacts[index];
              return Material(
                color: Colors.white,
                borderRadius: BorderRadius.circular(12),
                child: ListTile(
                  title: Text(contact.fullName),
                  subtitle: Text('${contact.relationship} · ${contact.phoneNumber}'),
                  trailing: IconButton(
                    icon: const Icon(Icons.delete_outline),
                    onPressed: () async {
                      await context.read<PatientRepository>().deleteNextOfKin(contact.id);
                      _reload();
                    },
                  ),
                ),
              );
            },
          );
        },
      ),
    );
  }
}
