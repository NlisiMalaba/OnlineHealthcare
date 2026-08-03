import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';
import 'telemedicine_session_page.dart';

class TelemedicinePage extends StatelessWidget {
  const TelemedicinePage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Telemedicine')),
      body: FutureBuilder<List<PatientAppointment>>(
        future: context.read<PatientRepository>().listAppointments(),
        builder: (context, snapshot) {
          if (!snapshot.hasData) {
            return const Center(child: CircularProgressIndicator());
          }
          final sessions = snapshot.data!
              .where((a) => a.status == 'Confirmed' && a.consultationType.toLowerCase().contains('virtual'))
              .toList();
          if (sessions.isEmpty) {
            return const Center(child: Text('No confirmed virtual appointments to join.'));
          }
          return ListView.builder(
            itemCount: sessions.length,
            itemBuilder: (context, index) {
              final appointment = sessions[index];
              return ListTile(
                title: Text(appointment.doctorName),
                subtitle: Text(appointment.scheduledAtUtc.toLocal().toString()),
                trailing: const Icon(Icons.videocam),
                onTap: () {
                  Navigator.of(context).push(
                    MaterialPageRoute(builder: (_) => TelemedicineSessionPage(appointment: appointment)),
                  );
                },
              );
            },
          );
        },
      ),
    );
  }
}
