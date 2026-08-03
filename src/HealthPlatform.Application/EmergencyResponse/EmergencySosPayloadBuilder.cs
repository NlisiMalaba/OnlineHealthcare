using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Prescriptions;

namespace HealthPlatform.Application.EmergencyResponse;

public interface IEmergencySosPayloadBuilder
{
    Task<(EmergencyHealthRecordSummaryDto Summary, IReadOnlyList<EmergencyActivePrescriptionDto> Prescriptions)>
        BuildAsync(Patient patient, CancellationToken ct);
}

public sealed class EmergencySosPayloadBuilder(
    IHealthRecordRepository healthRecordRepository,
    IHealthRecordEntryRepository healthRecordEntryRepository,
    IPrescriptionRepository prescriptionRepository) : IEmergencySosPayloadBuilder
{
    public async Task<(EmergencyHealthRecordSummaryDto Summary, IReadOnlyList<EmergencyActivePrescriptionDto> Prescriptions)>
        BuildAsync(Patient patient, CancellationToken ct)
    {
        var healthRecord = await healthRecordRepository.GetByPatientIdAsync(patient.Id, ct);
        var entryCount = 0;
        if (healthRecord is not null)
        {
            var entries = await healthRecordEntryRepository.ListByHealthRecordIdAsync(
                healthRecord.Id,
                patientVisibleOnly: true,
                ct);
            entryCount = entries.Count;
        }

        var summary = new EmergencyHealthRecordSummaryDto(
            healthRecord?.Id,
            patient.BloodType?.ToString(),
            patient.KnownAllergies,
            patient.ChronicConditions,
            entryCount);

        var active = await prescriptionRepository.ListActiveByPatientIdAsync(patient.Id, ct);
        var prescriptions = active
            .Select(MapPrescription)
            .ToList();

        return (summary, prescriptions);
    }

    private static EmergencyActivePrescriptionDto MapPrescription(Prescription prescription) =>
        new(
            prescription.Id,
            prescription.MedicationName,
            prescription.Dosage,
            prescription.Frequency,
            prescription.ExpiresAtUtc);
}
