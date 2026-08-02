using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Payments.CreditLine;
using HealthPlatform.Application.Payments.Instalments;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Domain.Payments.CreditLine;
using HealthPlatform.Domain.Payments.Instalments;
using MediatR;

namespace HealthPlatform.Application.Payments.CreditScoring.RecalculatePatientCreditScore;

public sealed class RecalculatePatientCreditScoreCommandHandler(
    IPatientRepository patientRepository,
    IPatientCreditLineRepository creditLineRepository,
    IPaymentRepository paymentRepository,
    IInstalmentPlanRepository instalmentPlanRepository,
    IInstalmentPaymentRepository instalmentPaymentRepository,
    ICreditScoringClient creditScoringClient,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider)
    : IRequestHandler<RecalculatePatientCreditScoreCommand, CreditScoreResult>
{
    private const string DefaultCurrency = "USD";

    public async Task<CreditScoreResult> Handle(
        RecalculatePatientCreditScoreCommand request,
        CancellationToken ct)
    {
        var patient = await patientRepository.GetByIdAsync(request.PatientId, ct)
            ?? throw new NotFoundException("PATIENT_NOT_FOUND", "Patient profile was not found.");

        var creditLine = await creditLineRepository.GetByPatientIdAsync(patient.Id, ct);
        var payments = await paymentRepository.ListForPatientAsync(patient.Id, ct);
        var missedInstalmentCount = await CountMissedInstalmentsAsync(patient.Id, ct);

        var completedCount = payments.Count(p => p.Status == PaymentStatus.Completed);
        var failedCount = payments.Count(p => p.Status == PaymentStatus.Failed);
        var outstanding = creditLine?.OutstandingBalanceMinorUnits ?? 0;
        var currentLimit = creditLine?.CreditLimitMinorUnits ?? 0;

        var scoreResult = await creditScoringClient.ScoreAsync(
            new CreditScoreRequest(
                patient.Id,
                completedCount,
                failedCount,
                missedInstalmentCount,
                outstanding,
                currentLimit),
            ct);

        var changedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        PatientCreditLine line;

        if (creditLine is null)
        {
            line = PatientCreditLine.Open(
                patient.Id,
                scoreResult.RecommendedCreditLimitMinorUnits,
                scoreResult.CreditScore,
                DefaultCurrency);
            line.AnnounceInitialLimit(changedAtUtc);
            await creditLineRepository.AddAsync(line, ct);
        }
        else
        {
            creditLine.ApplyScoreAndLimit(
                scoreResult.CreditScore,
                scoreResult.RecommendedCreditLimitMinorUnits,
                changedAtUtc);
            await creditLineRepository.UpdateAsync(creditLine, ct);
            line = creditLine;
        }

        foreach (var domainEvent in line.DomainEvents)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        line.ClearDomainEvents();
        await creditLineRepository.SaveChangesAsync(ct);

        return new CreditScoreResult(
            patient.Id,
            line.CreditScore,
            line.CreditLimitMinorUnits);
    }

    private async Task<int> CountMissedInstalmentsAsync(Guid patientId, CancellationToken ct)
    {
        var plans = await instalmentPlanRepository.ListForPatientAsync(patientId, ct);
        var missed = 0;

        foreach (var plan in plans)
        {
            var instalments = await instalmentPaymentRepository.ListForPlanAsync(plan.Id, ct);
            missed += instalments.Count(p => p.Status == InstalmentPaymentStatus.Missed);
        }

        return missed;
    }
}
