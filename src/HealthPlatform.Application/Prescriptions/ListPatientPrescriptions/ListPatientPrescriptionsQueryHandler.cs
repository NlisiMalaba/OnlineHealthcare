using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.Prescriptions.ListPatientPrescriptions;

public sealed class ListPatientPrescriptionsQueryHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IPrescriptionRepository prescriptionRepository)
    : IRequestHandler<ListPatientPrescriptionsQuery, IReadOnlyList<PrescriptionDto>>
{
    public async Task<IReadOnlyList<PrescriptionDto>> Handle(
        ListPatientPrescriptionsQuery request,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        var patient = await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        var prescriptions = await prescriptionRepository.ListByPatientIdAsync(patient.Id, ct);
        return prescriptions
            .OrderByDescending(p => p.IssuedAtUtc)
            .Select(p => p.ToDto())
            .ToList();
    }
}
