using MediatR;

namespace HealthPlatform.Application.Payments.CreditScoring;

public sealed record RecalculatePatientCreditScoreCommand(Guid PatientId) : IRequest<CreditScoreResult>;
