import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class HealthRecordPage extends StatelessWidget {
  const HealthRecordPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Health record')),
      body: FutureBuilder<HealthRecordView>(
        future: context.read<PatientRepository>().getHealthRecord(),
        builder: (context, snapshot) {
          if (!snapshot.hasData) {
            return const Center(child: CircularProgressIndicator());
          }
          final record = snapshot.data!;
          return ListView(
            padding: const EdgeInsets.all(16),
            children: [
              Text(
                'Record ${record.healthRecordId}',
                style: Theme.of(context).textTheme.titleMedium,
              ),
              Text('Created ${DateFormat.yMMMd().format(record.createdAtUtc.toLocal())}'),
              const SizedBox(height: 16),
              ...record.entries.map(
                (entry) => Padding(
                  padding: const EdgeInsets.only(bottom: 8),
                  child: Material(
                    color: Colors.white,
                    borderRadius: BorderRadius.circular(12),
                    child: ListTile(
                      title: Text(entry.entryType),
                      subtitle: Text(
                        '${entry.summary}\n${DateFormat.yMMMd().add_jm().format(entry.createdAtUtc.toLocal())}',
                      ),
                      isThreeLine: true,
                    ),
                  ),
                ),
              ),
            ],
          );
        },
      ),
    );
  }
}
