import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../data/models.dart';
import '../../data/patient_repository.dart';

class MedicationOrderPage extends StatefulWidget {
  const MedicationOrderPage({super.key, this.prescriptionId});

  final String? prescriptionId;

  @override
  State<MedicationOrderPage> createState() => _MedicationOrderPageState();
}

class _MedicationOrderPageState extends State<MedicationOrderPage> {
  List<PrescriptionItem> _prescriptions = [];
  List<PharmacySearchResult> _pharmacies = [];
  String? _prescriptionId;
  String? _pharmacyId;
  bool _loading = true;
  bool _ordering = false;
  String? _message;

  @override
  void initState() {
    super.initState();
    _prescriptionId = widget.prescriptionId;
    _load();
  }

  Future<void> _load() async {
    final repo = context.read<PatientRepository>();
    final prescriptions = await repo.listPrescriptions();
    final pharmacies = await repo.searchPharmacies();
    setState(() {
      _prescriptions = prescriptions.where((p) => p.status == 'active').toList();
      _pharmacies = pharmacies;
      _prescriptionId ??= _prescriptions.isNotEmpty ? _prescriptions.first.id : null;
      _pharmacyId = pharmacies.isNotEmpty ? pharmacies.first.pharmacyId : null;
      _loading = false;
    });
  }

  Future<void> _order() async {
    if (_prescriptionId == null || _pharmacyId == null) return;
    setState(() {
      _ordering = true;
      _message = null;
    });
    try {
      final order = await context.read<PatientRepository>().placeMedicationOrder(
            prescriptionId: _prescriptionId!,
            pharmacyId: _pharmacyId!,
            medicationSku: 'SKU-DEFAULT',
          );
      setState(() => _message = 'Order ${order.id} placed · ${order.status}');
    } catch (e) {
      setState(() => _message = e.toString());
    } finally {
      if (mounted) setState(() => _ordering = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Order medication')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(20),
              children: [
                DropdownButtonFormField<String>(
                  initialValue: _prescriptionId,
                  decoration: const InputDecoration(labelText: 'Prescription'),
                  items: _prescriptions
                      .map((p) => DropdownMenuItem(value: p.id, child: Text(p.medicationName)))
                      .toList(),
                  onChanged: (value) => setState(() => _prescriptionId = value),
                ),
                const SizedBox(height: 16),
                Text('Pharmacies with stock', style: Theme.of(context).textTheme.titleMedium),
                const SizedBox(height: 8),
                ..._pharmacies.map(
                  (pharmacy) {
                    final selected = _pharmacyId == pharmacy.pharmacyId;
                    return ListTile(
                      title: Text(pharmacy.name),
                      subtitle: Text(
                        '${pharmacy.address}'
                        '${pharmacy.distanceKilometers == null ? '' : ' · ${pharmacy.distanceKilometers!.toStringAsFixed(1)} km'}',
                      ),
                      selected: selected,
                      trailing: selected ? const Icon(Icons.check_circle) : null,
                      onTap: () => setState(() => _pharmacyId = pharmacy.pharmacyId),
                    );
                  },
                ),
                if (_message != null) ...[
                  const SizedBox(height: 12),
                  Text(_message!),
                ],
                const SizedBox(height: 24),
                FilledButton(
                  onPressed: _ordering ? null : _order,
                  child: Text(_ordering ? 'Placing order…' : 'Place order'),
                ),
              ],
            ),
    );
  }
}
