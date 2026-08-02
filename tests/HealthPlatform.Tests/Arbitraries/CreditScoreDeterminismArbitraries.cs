using FsCheck;
using HealthPlatform.Application.Payments.CreditScoring;

namespace HealthPlatform.Tests.Arbitraries;

public static class CreditScoreDeterminismArbitraries
{
    public static Arbitrary<CreditScoreRequest> CreditScoreRequest() =>
        (from patientId in Arb.Default.Guid().Generator
         from completed in Gen.Choose(0, 50)
         from failed in Gen.Choose(0, 50)
         from missed in Gen.Choose(0, 50)
         from outstanding in Gen.Choose(0, 1_000_000).Select(i => (long)i)
         from limit in Gen.Choose(0, 1_000_000).Select(i => (long)i)
         select new CreditScoreRequest(
             patientId,
             completed,
             failed,
             missed,
             outstanding,
             limit))
        .ToArbitrary();
}
