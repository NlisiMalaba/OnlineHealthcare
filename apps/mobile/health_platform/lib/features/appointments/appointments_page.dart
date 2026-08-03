import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';
import '../queue/patient_queue_page.dart';
import '../telemedicine/telemedicine_session_page.dart';

class AppointmentsPage extends StatefulWidget {
  const AppointmentsPage({super.key});

  @override
  State<AppointmentsPage> createState() => _AppointmentsPageState();
}

class _AppointmentsPageState extends State<AppointmentsPage> {
  late Future<List<PatientAppointment>> _future;

  @override
  void initState() {
    super.initState();
    _future = context.read<PatientRepository>().listAppointments();
  }

  void _reload() {
    setState(() {
      _future = context.read<PatientRepository>().listAppointments();
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Appointments')),
      body: FutureBuilder<List<PatientAppointment>>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text('${snapshot.error}'));
          }
          final items = snapshot.data ?? [];
          if (items.isEmpty) {
            return const Center(child: Text('No appointments yet. Search for a doctor to book.'));
          }
          return ListView.separated(
            padding: const EdgeInsets.all(16),
            itemCount: items.length,
            separatorBuilder: (context, index) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final appointment = items[index];
              final canJoin = appointment.status == 'Confirmed' &&
                  appointment.consultationType.toLowerCase().contains('virtual');
              final canJoinQueue = appointment.status == 'Confirmed' &&
                  appointment.consultationType.toLowerCase().contains('physical');
              return Material(
                color: Colors.white,
                borderRadius: BorderRadius.circular(12),
                child: ListTile(
                  title: Text(appointment.doctorName),
                  subtitle: Text(
                    '${DateFormat.yMMMd().add_jm().format(appointment.scheduledAtUtc.toLocal())}\n'
                    '${appointment.consultationType} · ${appointment.status}',
                  ),
                  isThreeLine: true,
                  trailing: Wrap(
                    spacing: 4,
                    children: [
                      if (canJoin)
                        IconButton(
                          tooltip: 'Join session',
                          icon: const Icon(Icons.videocam),
                          onPressed: () {
                            Navigator.of(context).push(
                              MaterialPageRoute(
                                builder: (_) => TelemedicineSessionPage(appointment: appointment),
                              ),
                            );
                          },
                        ),
                      if (canJoinQueue)
                        IconButton(
                          tooltip: 'Clinic queue',
                          icon: const Icon(Icons.queue),
                          onPressed: () {
                            Navigator.of(context).push(
                              MaterialPageRoute(
                                builder: (_) => PatientQueuePage(appointment: appointment),
                              ),
                            );
                          },
                        ),
                      if (appointment.status != 'Cancelled')
                        IconButton(
                          tooltip: 'Cancel',
                          icon: const Icon(Icons.cancel_outlined),
                          onPressed: () async {
                            await context.read<PatientRepository>().cancelAppointment(
                                  appointment.appointmentId,
                                  reason: 'Cancelled by patient',
                                );
                            _reload();
                          },
                        ),
                    ],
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
