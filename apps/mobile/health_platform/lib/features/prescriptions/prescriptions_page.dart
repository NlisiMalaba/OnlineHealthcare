import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';
import '../pharmacy/medication_order_page.dart';

class PrescriptionsPage extends StatelessWidget {
  const PrescriptionsPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Prescriptions')),
      body: FutureBuilder<List<PrescriptionItem>>(
        future: context.read<PatientRepository>().listPrescriptions(),
        builder: (context, snapshot) {
          if (!snapshot.hasData) {
            return const Center(child: CircularProgressIndicator());
          }
          final items = snapshot.data!;
          return ListView.separated(
            padding: const EdgeInsets.all(16),
            itemCount: items.length,
            separatorBuilder: (context, index) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final rx = items[index];
              return Material(
                color: Colors.white,
                borderRadius: BorderRadius.circular(12),
                child: ListTile(
                  title: Text(rx.medicationName),
                  subtitle: Text(
                    '${rx.dosage} · ${rx.frequency}\n'
                    '${rx.status} · expires ${DateFormat.yMMMd().format(rx.expiresAtUtc.toLocal())}',
                  ),
                  isThreeLine: true,
                  trailing: rx.status == 'active'
                      ? TextButton(
                          child: const Text('Order'),
                          onPressed: () {
                            Navigator.of(context).push(
                              MaterialPageRoute(
                                builder: (_) => MedicationOrderPage(prescriptionId: rx.id),
                              ),
                            );
                          },
                        )
                      : null,
                ),
              );
            },
          );
        },
      ),
    );
  }
}
