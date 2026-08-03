import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class BookAppointmentPage extends StatefulWidget {
  const BookAppointmentPage({super.key, required this.doctor});

  final DoctorSearchResult doctor;

  @override
  State<BookAppointmentPage> createState() => _BookAppointmentPageState();
}

class _BookAppointmentPageState extends State<BookAppointmentPage> {
  List<AvailabilitySlot> _slots = [];
  AvailabilitySlot? _selected;
  String _consultationType = 'Virtual';
  bool _loading = true;
  bool _booking = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _loadSlots();
  }

  Future<void> _loadSlots() async {
    try {
      final slots = await context.read<PatientRepository>().listDoctorSlots(widget.doctor.doctorId);
      setState(() => _slots = slots);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  DateTime _nextOccurrence(AvailabilitySlot slot) {
    final now = DateTime.now().toUtc();
    final dayNames = {
      'Monday': DateTime.monday,
      'Tuesday': DateTime.tuesday,
      'Wednesday': DateTime.wednesday,
      'Thursday': DateTime.thursday,
      'Friday': DateTime.friday,
      'Saturday': DateTime.saturday,
      'Sunday': DateTime.sunday,
    };
    final target = dayNames[slot.dayOfWeek] ?? DateTime.monday;
    var date = DateTime.utc(now.year, now.month, now.day);
    while (date.weekday != target) {
      date = date.add(const Duration(days: 1));
    }
    final parts = slot.startTime.split(':');
    final hour = int.tryParse(parts[0]) ?? 9;
    final minute = parts.length > 1 ? int.tryParse(parts[1]) ?? 0 : 0;
    var scheduled = DateTime.utc(date.year, date.month, date.day, hour, minute);
    if (!scheduled.isAfter(now)) {
      scheduled = scheduled.add(const Duration(days: 7));
    }
    return scheduled;
  }

  Future<void> _book() async {
    if (_selected == null) return;
    setState(() {
      _booking = true;
      _error = null;
    });
    try {
      final appointment = await context.read<PatientRepository>().bookAppointment(
            doctorId: widget.doctor.doctorId,
            slotId: _selected!.id,
            scheduledAtUtc: _nextOccurrence(_selected!),
            consultationType: _consultationType,
          );
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Booked ${appointment.appointmentId} · ${appointment.status}')),
      );
      Navigator.of(context).pop();
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _booking = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(widget.doctor.name)),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(20),
              children: [
                Text(widget.doctor.specialty, style: Theme.of(context).textTheme.titleMedium),
                const SizedBox(height: 16),
                DropdownButtonFormField<String>(
                  initialValue: _consultationType,
                  decoration: const InputDecoration(labelText: 'Consultation type'),
                  items: const [
                    DropdownMenuItem(value: 'Virtual', child: Text('Virtual')),
                    DropdownMenuItem(value: 'Physical', child: Text('Physical')),
                  ],
                  onChanged: (value) => setState(() => _consultationType = value ?? 'Virtual'),
                ),
                const SizedBox(height: 16),
                Text('Available slots', style: Theme.of(context).textTheme.titleMedium),
                const SizedBox(height: 8),
                ..._slots.map((slot) {
                  final selected = _selected?.id == slot.id;
                  return ListTile(
                    title: Text('${slot.dayOfWeek} ${slot.startTime}–${slot.endTime}'),
                    subtitle: Text('${slot.appointmentType} · ${slot.slotDurationMinutes} min'),
                    selected: selected,
                    trailing: selected ? const Icon(Icons.check_circle) : null,
                    onTap: () => setState(() => _selected = slot),
                  );
                }),
                if (_selected != null)
                  Padding(
                    padding: const EdgeInsets.only(top: 8),
                    child: Text(
                      'Next booking time: ${DateFormat.yMMMd().add_jm().format(_nextOccurrence(_selected!))}',
                    ),
                  ),
                if (_error != null) ...[
                  const SizedBox(height: 12),
                  Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
                ],
                const SizedBox(height: 24),
                FilledButton(
                  onPressed: _booking || _selected == null ? null : _book,
                  child: Text(_booking ? 'Booking…' : 'Book appointment'),
                ),
              ],
            ),
    );
  }
}
