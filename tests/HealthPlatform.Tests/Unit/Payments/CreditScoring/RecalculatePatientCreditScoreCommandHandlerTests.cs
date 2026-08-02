using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Payments.CreditLine;
using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Application.Payments.CreditScoring.RecalculatePatientCreditScore;
using HealthPlatform.Application.Payments.Instalments;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Domain.Payments.CreditLine;
using HealthPlatform.Domain.Payments.Instalments;
using HealthPlatform.Tests.Support;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Payments.CreditScoring;

public sealed class RecalculatePatientCreditScoreCommandHandlerTests
{
    [Fact]
    public async Task Handle_creates_credit_line_and_publishes_limit_changed_event()
    {
        var patient = Patient.RegisterWithEmail(Guid.CreateVersion7(), "Test Patient", "credit-new@example.com");
        patient.ClearDomainEvents();

        var patientRepository = new Mock<IPatientRepository>();
        patientRepository.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        var creditLineRepository = new Mock<IPatientCreditLineRepository>();
        creditLineRepository.Setup(r => r.GetByPatientIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PatientCreditLine?)null);
        PatientCreditLine? saved = null;
        creditLineRepository
            .Setup(r => r.AddAsync(It.IsAny<PatientCreditLine>(), It.IsAny<CancellationToken>()))
            .Callback<PatientCreditLine, CancellationToken>((line, _) => saved = line)
            .Returns(Task.CompletedTask);
        creditLineRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository.Setup(r => r.ListForPatientAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Payment>());

        var planRepository = new Mock<IInstalmentPlanRepository>();
        planRepository.Setup(r => r.ListForPatientAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<InstalmentPlan>());

        var scoringClient = new Mock<ICreditScoringClient>();
        scoringClient
            .Setup(c => c.ScoreAsync(It.IsAny<CreditScoreRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CreditScoreResult(patient.Id, 500m, 18_182));

        var outbox = new Mock<IOutboxRepository>();
        var publisher = new Mock<IDomainEventPublisher>();

        var handler = new RecalculatePatientCreditScoreCommandHandler(
            patientRepository.Object,
            creditLineRepository.Object,
            paymentRepository.Object,
            planRepository.Object,
            new Mock<IInstalmentPaymentRepository>().Object,
            scoringClient.Object,
            outbox.Object,
            publisher.Object,
            new FakeTimeProvider(DateTime.UtcNow));

        var result = await handler.Handle(
            new RecalculatePatientCreditScoreCommand(patient.Id),
            CancellationToken.None);

        Assert.Equal(500m, result.CreditScore);
        Assert.Equal(18_182, result.RecommendedCreditLimitMinorUnits);
        Assert.NotNull(saved);
        outbox.Verify(o => o.EnqueueAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        publisher.Verify(p => p.PublishAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_updates_existing_line_when_score_changes()
    {
        var patient = Patient.RegisterWithEmail(Guid.CreateVersion7(), "Test Patient", "credit-upd@example.com");
        patient.ClearDomainEvents();
        var line = PatientCreditLine.Open(patient.Id, 10_000, 500m, "USD");

        var patientRepository = new Mock<IPatientRepository>();
        patientRepository.Setup(r => r.GetByIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        var creditLineRepository = new Mock<IPatientCreditLineRepository>();
        creditLineRepository.Setup(r => r.GetByPatientIdAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(line);
        creditLineRepository.Setup(r => r.UpdateAsync(line, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        creditLineRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository.Setup(r => r.ListForPatientAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Payment>());

        var planRepository = new Mock<IInstalmentPlanRepository>();
        planRepository.Setup(r => r.ListForPatientAsync(patient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<InstalmentPlan>());

        var scoringClient = new Mock<ICreditScoringClient>();
        scoringClient
            .Setup(c => c.ScoreAsync(It.IsAny<CreditScoreRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CreditScoreResult(patient.Id, 650m, 31_818));

        var handler = new RecalculatePatientCreditScoreCommandHandler(
            patientRepository.Object,
            creditLineRepository.Object,
            paymentRepository.Object,
            planRepository.Object,
            new Mock<IInstalmentPaymentRepository>().Object,
            scoringClient.Object,
            new Mock<IOutboxRepository>().Object,
            new Mock<IDomainEventPublisher>().Object,
            new FakeTimeProvider(DateTime.UtcNow));

        var result = await handler.Handle(
            new RecalculatePatientCreditScoreCommand(patient.Id),
            CancellationToken.None);

        Assert.Equal(650m, result.CreditScore);
        Assert.Equal(31_818, line.CreditLimitMinorUnits);
    }

    [Fact]
    public async Task Validator_requires_patient_id()
    {
        var validator = new RecalculatePatientCreditScoreCommandValidator();
        var result = await validator.ValidateAsync(new RecalculatePatientCreditScoreCommand(Guid.Empty));
        Assert.False(result.IsValid);
    }
}
