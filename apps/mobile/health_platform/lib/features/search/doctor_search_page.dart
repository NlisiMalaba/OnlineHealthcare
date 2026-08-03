import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:provider/provider.dart';

import '../../core/app_config.dart';
import '../../data/models.dart';
import '../../data/patient_repository.dart';
import '../appointments/book_appointment_page.dart';

class DoctorSearchPage extends StatefulWidget {
  const DoctorSearchPage({super.key});

  @override
  State<DoctorSearchPage> createState() => _DoctorSearchPageState();
}

class _DoctorSearchPageState extends State<DoctorSearchPage> with SingleTickerProviderStateMixin {
  late final TabController _tabs;
  final _specialty = TextEditingController();
  List<DoctorSearchResult> _results = [];
  bool _loading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _tabs = TabController(length: 2, vsync: this);
    _search();
  }

  @override
  void dispose() {
    _tabs.dispose();
    _specialty.dispose();
    super.dispose();
  }

  Future<void> _search() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final results = await context.read<PatientRepository>().searchDoctors(
            specialty: _specialty.text.trim(),
            patientLatitude: AppConfig.defaultLatitude,
            patientLongitude: AppConfig.defaultLongitude,
          );
      setState(() => _results = results);
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 12, 16, 0),
          child: Row(
            children: [
              Expanded(
                child: TextField(
                  controller: _specialty,
                  decoration: const InputDecoration(
                    labelText: 'Specialty filter',
                    prefixIcon: Icon(Icons.filter_list),
                  ),
                  onSubmitted: (_) => _search(),
                ),
              ),
              const SizedBox(width: 8),
              IconButton.filled(onPressed: _search, icon: const Icon(Icons.search)),
            ],
          ),
        ),
        TabBar(
          controller: _tabs,
          tabs: const [
            Tab(text: 'List'),
            Tab(text: 'Map'),
          ],
        ),
        if (_error != null)
          Padding(
            padding: const EdgeInsets.all(12),
            child: Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
          ),
        Expanded(
          child: _loading
              ? const Center(child: CircularProgressIndicator())
              : TabBarView(
                  controller: _tabs,
                  children: [
                    _DoctorList(results: _results),
                    _DoctorMap(results: _results),
                  ],
                ),
        ),
      ],
    );
  }
}

class _DoctorList extends StatelessWidget {
  const _DoctorList({required this.results});

  final List<DoctorSearchResult> results;

  @override
  Widget build(BuildContext context) {
    if (results.isEmpty) {
      return const Center(child: Text('No doctors matched your filters.'));
    }
    return ListView.separated(
      padding: const EdgeInsets.all(16),
      itemCount: results.length,
      separatorBuilder: (context, index) => const SizedBox(height: 8),
      itemBuilder: (context, index) {
        final doctor = results[index];
        return Material(
          color: Colors.white,
          borderRadius: BorderRadius.circular(12),
          child: ListTile(
            title: Text(doctor.name),
            subtitle: Text(
              '${doctor.specialty} · ★ ${doctor.averageRating.toStringAsFixed(1)}'
              '${doctor.distanceKilometers == null ? '' : ' · ${doctor.distanceKilometers!.toStringAsFixed(1)} km'}'
              '\nVirtual from \$${doctor.virtualFee.toStringAsFixed(0)}',
            ),
            isThreeLine: true,
            trailing: const Icon(Icons.chevron_right),
            onTap: () {
              Navigator.of(context).push(
                MaterialPageRoute(builder: (_) => BookAppointmentPage(doctor: doctor)),
              );
            },
          ),
        );
      },
    );
  }
}

class _DoctorMap extends StatelessWidget {
  const _DoctorMap({required this.results});

  final List<DoctorSearchResult> results;

  @override
  Widget build(BuildContext context) {
    final markers = results
        .where((d) => d.latitude != null && d.longitude != null)
        .map(
          (d) => Marker(
            point: LatLng(d.latitude!, d.longitude!),
            width: 40,
            height: 40,
            child: GestureDetector(
              onTap: () {
                Navigator.of(context).push(
                  MaterialPageRoute(builder: (_) => BookAppointmentPage(doctor: d)),
                );
              },
              child: const Icon(Icons.location_on, color: Color(0xFF0B6E4F), size: 36),
            ),
          ),
        )
        .toList();

    return FlutterMap(
      options: MapOptions(
        initialCenter: const LatLng(AppConfig.defaultLatitude, AppConfig.defaultLongitude),
        initialZoom: 12,
      ),
      children: [
        TileLayer(
          urlTemplate: 'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
          userAgentPackageName: 'com.healthplatform.health_platform',
        ),
        MarkerLayer(markers: markers),
      ],
    );
  }
}
