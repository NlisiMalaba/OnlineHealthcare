import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/session/auth_session.dart';
import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';
import '../doctor_appointments/doctor_appointments_page.dart';
import '../doctor_patients/doctor_patients_page.dart';
import '../doctor_prescriptions/issue_prescription_page.dart';
import '../doctor_queue/doctor_queue_page.dart';
import '../doctor_referrals/create_referral_page.dart';
import '../notifications/notifications_page.dart';

class DoctorShell extends StatefulWidget {
  const DoctorShell({super.key});

  @override
  State<DoctorShell> createState() => _DoctorShellState();
}

class _DoctorShellState extends State<DoctorShell> {
  int _index = 0;

  static const _titles = [
    'Appointments',
    'Queue',
    'Care',
    'Patients',
    'More',
  ];

  @override
  Widget build(BuildContext context) {
    final pages = [
      const DoctorAppointmentsPage(embedded: true),
      const DoctorQueuePage(embedded: true),
      const _DoctorCareHubPage(),
      const DoctorPatientsPage(embedded: true),
      const _DoctorMorePage(),
    ];

    return Scaffold(
      appBar: AppBar(
        title: Text(_titles[_index]),
        actions: [
          const NotificationBellButton(),
          if (_index == 0)
            IconButton(
              tooltip: 'Sign out',
              onPressed: () => context.read<AuthSession>().signOut(),
              icon: const Icon(Icons.logout),
            ),
        ],
      ),
      body: IndexedStack(index: _index, children: pages),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _index,
        onDestinationSelected: (i) => setState(() => _index = i),
        destinations: const [
          NavigationDestination(
            icon: Icon(Icons.event_available_outlined),
            selectedIcon: Icon(Icons.event_available),
            label: 'Appts',
          ),
          NavigationDestination(
            icon: Icon(Icons.queue_outlined),
            selectedIcon: Icon(Icons.queue),
            label: 'Queue',
          ),
          NavigationDestination(
            icon: Icon(Icons.medical_services_outlined),
            selectedIcon: Icon(Icons.medical_services),
            label: 'Care',
          ),
          NavigationDestination(
            icon: Icon(Icons.people_outline),
            selectedIcon: Icon(Icons.people),
            label: 'Patients',
          ),
          NavigationDestination(icon: Icon(Icons.menu), label: 'More'),
        ],
      ),
    );
  }
}

class _DoctorCareHubPage extends StatelessWidget {
  const _DoctorCareHubPage();

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<DoctorDashboard>(
      future: context.read<DoctorRepository>().getDashboard(),
      builder: (context, snapshot) {
        final patients = snapshot.data?.patients ?? const <DoctorPatientSummary>[];
        return ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Text(
              'Clinical tools',
              style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700),
            ),
            const SizedBox(height: 8),
            Text(
              'Issue prescriptions, create referrals, and open telemedicine from the appointment list.',
              style: Theme.of(context).textTheme.bodyMedium,
            ),
            const SizedBox(height: 16),
            ListTile(
              leading: const Icon(Icons.medication_outlined),
              title: const Text('Issue prescription'),
              subtitle: const Text('Active Rx with default 30-day expiry'),
              trailing: const Icon(Icons.chevron_right),
              onTap: () => Navigator.of(context).push(
                MaterialPageRoute(
                  builder: (_) => IssuePrescriptionPage(patients: patients),
                ),
              ),
            ),
            ListTile(
              leading: const Icon(Icons.share_outlined),
              title: const Text('Create referral'),
              subtitle: const Text('Requires patient consent timestamp'),
              trailing: const Icon(Icons.chevron_right),
              onTap: () => Navigator.of(context).push(
                MaterialPageRoute(
                  builder: (_) => CreateReferralPage(patients: patients),
                ),
              ),
            ),
            ListTile(
              leading: const Icon(Icons.event_available_outlined),
              title: const Text('Open appointments'),
              subtitle: const Text('Join virtual sessions and reschedule'),
              trailing: const Icon(Icons.chevron_right),
              onTap: () => Navigator.of(context).push(
                MaterialPageRoute(builder: (_) => const DoctorAppointmentsPage()),
              ),
            ),
          ],
        );
      },
    );
  }
}

class _DoctorMorePage extends StatelessWidget {
  const _DoctorMorePage();

  @override
  Widget build(BuildContext context) {
    final name = context.watch<AuthSession>().displayName ?? 'Doctor';
    return ListView(
      children: [
        ListTile(
          leading: const Icon(Icons.badge_outlined),
          title: Text(name),
          subtitle: const Text('Doctor workspace'),
        ),
        const Divider(),
        ListTile(
          leading: const Icon(Icons.event_available),
          title: const Text('Appointments'),
          onTap: () => Navigator.of(context).push(
            MaterialPageRoute(builder: (_) => const DoctorAppointmentsPage()),
          ),
        ),
        ListTile(
          leading: const Icon(Icons.queue),
          title: const Text('Queue management'),
          onTap: () => Navigator.of(context).push(
            MaterialPageRoute(builder: (_) => const DoctorQueuePage()),
          ),
        ),
        ListTile(
          leading: const Icon(Icons.people_outline),
          title: const Text('Patients'),
          onTap: () => Navigator.of(context).push(
            MaterialPageRoute(builder: (_) => const DoctorPatientsPage()),
          ),
        ),
        const Divider(),
        ListTile(
          leading: const Icon(Icons.logout),
          title: const Text('Sign out'),
          onTap: () => context.read<AuthSession>().signOut(),
        ),
      ],
    );
  }
}
