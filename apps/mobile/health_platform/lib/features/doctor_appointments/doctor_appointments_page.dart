import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';
import '../doctor_telemedicine/doctor_telemedicine_session_page.dart';

class DoctorAppointmentsPage extends StatefulWidget {
  const DoctorAppointmentsPage({super.key, this.embedded = false});

  final bool embedded;

  @override
  State<DoctorAppointmentsPage> createState() => _DoctorAppointmentsPageState();
}

class _DoctorAppointmentsPageState extends State<DoctorAppointmentsPage> {
  late Future<DoctorDashboard> _future;

  @override
  void initState() {
    super.initState();
    _future = context.read<DoctorRepository>().getDashboard();
  }

  Future<void> _reload() async {
    setState(() {
      _future = context.read<DoctorRepository>().getDashboard();
    });
    await _future;
  }

  Future<void> _reschedule(DoctorAppointment appointment) async {
    final repo = context.read<DoctorRepository>();
    final slots = await repo.listMyAvailabilitySlots();
    if (!mounted) return;
    if (slots.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('No availability slots configured.')),
      );
      return;
    }

    final selected = await showModalBottomSheet<DoctorAvailabilitySlot>(
      context: context,
      builder: (context) => SafeArea(
        child: ListView(
          shrinkWrap: true,
          children: [
            const ListTile(title: Text('Choose a slot window')),
            ...slots.map(
              (slot) => ListTile(
                title: Text('${slot.dayOfWeek} · ${slot.startTime}–${slot.endTime}'),
                subtitle: Text('${slot.appointmentType} · ${slot.slotDurationMinutes} min'),
                onTap: () => Navigator.pop(context, slot),
              ),
            ),
          ],
        ),
      ),
    );
    if (selected == null || !mounted) return;

    final newTime = appointment.scheduledAtUtc.add(const Duration(days: 1));
    await repo.rescheduleAppointment(
      appointmentId: appointment.appointmentId,
      newSlotId: selected.id,
      newScheduledAtUtc: newTime,
    );
    if (!mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(content: Text('Appointment rescheduled.')),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    final body = RefreshIndicator(
      onRefresh: _reload,
      child: FutureBuilder<DoctorDashboard>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return ListView(
              children: [
                Padding(
                  padding: const EdgeInsets.all(24),
                  child: Text(snapshot.error.toString()),
                ),
              ],
            );
          }

          final appointments = snapshot.data!.upcomingAppointments;
          if (appointments.isEmpty) {
            return ListView(
              children: const [
                SizedBox(height: 80),
                Center(child: Text('No upcoming appointments.')),
              ],
            );
          }

          return ListView.separated(
            padding: const EdgeInsets.all(16),
            itemCount: appointments.length,
            separatorBuilder: (_, _) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final appt = appointments[index];
              final isVirtual = appt.consultationType.toLowerCase().contains('virtual');
              return Material(
                color: Colors.white,
                borderRadius: BorderRadius.circular(16),
                child: Padding(
                  padding: const EdgeInsets.all(16),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        appt.patientName,
                        style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w600),
                      ),
                      const SizedBox(height: 4),
                      Text('${appt.consultationType} · ${appt.status}'),
                      Text(appt.scheduledAtUtc.toLocal().toString()),
                      const SizedBox(height: 12),
                      Wrap(
                        spacing: 8,
                        runSpacing: 8,
                        children: [
                          if (isVirtual)
                            FilledButton.tonal(
                              onPressed: () {
                                Navigator.of(context).push(
                                  MaterialPageRoute(
                                    builder: (_) => DoctorTelemedicineSessionPage(appointment: appt),
                                  ),
                                );
                              },
                              child: const Text('Join session'),
                            ),
                          OutlinedButton(
                            onPressed: () => _reschedule(appt),
                            child: const Text('Reschedule'),
                          ),
                        ],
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

    if (widget.embedded) return body;
    return Scaffold(
      appBar: AppBar(title: const Text('Appointments')),
      body: body,
    );
  }
}
