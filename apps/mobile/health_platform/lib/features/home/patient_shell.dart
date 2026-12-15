import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/session/auth_session.dart';
import '../appointments/appointments_page.dart';
import '../health_records/health_record_page.dart';
import '../notifications/notifications_page.dart';
import '../prescriptions/prescriptions_page.dart';
import '../profile/profile_page.dart';
import '../search/doctor_search_page.dart';
import '../telemedicine/telemedicine_page.dart';

class PatientShell extends StatefulWidget {
  const PatientShell({super.key});

  @override
  State<PatientShell> createState() => _PatientShellState();
}

class _PatientShellState extends State<PatientShell> {
  int _index = 0;

  static const _titles = [
    'Home',
    'Find doctors',
    'Care',
    'More',
  ];

  @override
  Widget build(BuildContext context) {
    final pages = [
      _HomeDashboard(onOpenTab: (i) => setState(() => _index = i)),
      const DoctorSearchPage(),
      const _CareHubPage(),
      const _MorePage(),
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
          NavigationDestination(icon: Icon(Icons.home_outlined), selectedIcon: Icon(Icons.home), label: 'Home'),
          NavigationDestination(icon: Icon(Icons.search), label: 'Doctors'),
          NavigationDestination(icon: Icon(Icons.medical_services_outlined), label: 'Care'),
          NavigationDestination(icon: Icon(Icons.menu), label: 'More'),
        ],
      ),
    );
  }
}

class _HomeDashboard extends StatelessWidget {
  const _HomeDashboard({required this.onOpenTab});

  final ValueChanged<int> onOpenTab;

  @override
  Widget build(BuildContext context) {
    final name = context.watch<AuthSession>().displayName ?? 'Patient';
    return ListView(
      padding: const EdgeInsets.all(20),
      children: [
        Text('Hello, $name', style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w700)),
        const SizedBox(height: 8),
        Text(
          'Find a doctor, manage appointments and prescriptions, and review your health record.',
          style: Theme.of(context).textTheme.bodyLarge,
        ),
        const SizedBox(height: 24),
        _QuickAction(
          title: 'Find a doctor',
          subtitle: 'Search by specialty and distance',
          icon: Icons.search,
          onTap: () => onOpenTab(1),
        ),
        _QuickAction(
          title: 'My appointments',
          subtitle: 'Join telemedicine or cancel',
          icon: Icons.event_available,
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const AppointmentsPage())),
        ),
        _QuickAction(
          title: 'Prescriptions',
          subtitle: 'View active and past prescriptions',
          icon: Icons.medication_outlined,
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const PrescriptionsPage())),
        ),
        _QuickAction(
          title: 'Health record',
          subtitle: 'Review consultations and notes',
          icon: Icons.folder_shared_outlined,
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const HealthRecordPage())),
        ),
      ],
    );
  }
}

class _CareHubPage extends StatelessWidget {
  const _CareHubPage();

  @override
  Widget build(BuildContext context) {
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        ListTile(
          leading: const Icon(Icons.medication_outlined),
          title: const Text('Prescriptions'),
          trailing: const Icon(Icons.chevron_right),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const PrescriptionsPage())),
        ),
        ListTile(
          leading: const Icon(Icons.videocam_outlined),
          title: const Text('Telemedicine'),
          trailing: const Icon(Icons.chevron_right),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const TelemedicinePage())),
        ),
        ListTile(
          leading: const Icon(Icons.folder_shared_outlined),
          title: const Text('Health record'),
          trailing: const Icon(Icons.chevron_right),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const HealthRecordPage())),
        ),
      ],
    );
  }
}

class _MorePage extends StatelessWidget {
  const _MorePage();

  @override
  Widget build(BuildContext context) {
    return ListView(
      children: [
        ListTile(
          leading: const Icon(Icons.person_outline),
          title: const Text('Profile'),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const ProfilePage())),
        ),
        ListTile(
          leading: const Icon(Icons.folder_shared_outlined),
          title: const Text('Health record'),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const HealthRecordPage())),
        ),
        ListTile(
          leading: const Icon(Icons.event_available),
          title: const Text('Appointments'),
          onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const AppointmentsPage())),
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

class _QuickAction extends StatelessWidget {
  const _QuickAction({
    required this.title,
    required this.subtitle,
    required this.icon,
    required this.onTap,
  });

  final String title;
  final String subtitle;
  final IconData icon;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: Material(
        color: Colors.white,
        borderRadius: BorderRadius.circular(16),
        child: InkWell(
          borderRadius: BorderRadius.circular(16),
          onTap: onTap,
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Row(
              children: [
                CircleAvatar(
                  backgroundColor: theme.colorScheme.primary.withValues(alpha: 0.12),
                  child: Icon(icon, color: theme.colorScheme.primary),
                ),
                const SizedBox(width: 16),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(title, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w600)),
                      Text(subtitle, style: theme.textTheme.bodyMedium),
                    ],
                  ),
                ),
                const Icon(Icons.chevron_right),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
