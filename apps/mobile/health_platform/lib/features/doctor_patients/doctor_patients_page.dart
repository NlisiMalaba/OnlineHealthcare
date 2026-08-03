import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/doctor_models.dart';
import '../../data/doctor_repository.dart';
import '../doctor_health_records/patient_health_record_page.dart';
import '../doctor_prescriptions/issue_prescription_page.dart';
import '../doctor_referrals/create_referral_page.dart';

class DoctorPatientsPage extends StatefulWidget {
  const DoctorPatientsPage({super.key, this.embedded = false});

  final bool embedded;

  @override
  State<DoctorPatientsPage> createState() => _DoctorPatientsPageState();
}

class _DoctorPatientsPageState extends State<DoctorPatientsPage> {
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

          final patients = snapshot.data!.patients;
          if (patients.isEmpty) {
            return ListView(
              children: const [
                SizedBox(height: 80),
                Center(child: Text('No patients on your panel yet.')),
              ],
            );
          }

          return ListView.separated(
            padding: const EdgeInsets.all(16),
            itemCount: patients.length,
            separatorBuilder: (_, _) => const SizedBox(height: 8),
            itemBuilder: (context, index) {
              final patient = patients[index];
              return Material(
                color: Colors.white,
                borderRadius: BorderRadius.circular(16),
                child: ListTile(
                  contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
                  title: Text(patient.patientName),
                  subtitle: Text(
                    patient.activePrescriptions.isEmpty
                        ? 'No active prescriptions'
                        : 'Rx: ${patient.activePrescriptions.join(', ')}',
                  ),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () async {
                    final action = await showModalBottomSheet<String>(
                      context: context,
                      builder: (context) => SafeArea(
                        child: Column(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            ListTile(
                              leading: const Icon(Icons.folder_shared_outlined),
                              title: const Text('Health record'),
                              onTap: () => Navigator.pop(context, 'record'),
                            ),
                            ListTile(
                              leading: const Icon(Icons.medication_outlined),
                              title: const Text('Issue prescription'),
                              onTap: () => Navigator.pop(context, 'rx'),
                            ),
                            ListTile(
                              leading: const Icon(Icons.share_outlined),
                              title: const Text('Create referral'),
                              onTap: () => Navigator.pop(context, 'referral'),
                            ),
                          ],
                        ),
                      ),
                    );
                    if (!context.mounted || action == null) return;
                    switch (action) {
                      case 'record':
                        await Navigator.of(context).push(
                          MaterialPageRoute(
                            builder: (_) => PatientHealthRecordPage(patient: patient),
                          ),
                        );
                      case 'rx':
                        await Navigator.of(context).push(
                          MaterialPageRoute(
                            builder: (_) => IssuePrescriptionPage(
                              patients: patients,
                              initialPatientId: patient.patientId,
                            ),
                          ),
                        );
                      case 'referral':
                        await Navigator.of(context).push(
                          MaterialPageRoute(
                            builder: (_) => CreateReferralPage(
                              patients: patients,
                              initialPatientId: patient.patientId,
                            ),
                          ),
                        );
                    }
                  },
                ),
              );
            },
          );
        },
      ),
    );

    if (widget.embedded) return body;
    return Scaffold(
      appBar: AppBar(title: const Text('Patients')),
      body: body,
    );
  }
}
