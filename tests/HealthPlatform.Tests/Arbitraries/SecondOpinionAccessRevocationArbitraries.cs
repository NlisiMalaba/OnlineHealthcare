using FsCheck;
using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Tests.Arbitraries;

public sealed record SecondOpinionAccessRevocationCase(
    SecondOpinionResponseAction Action,
    int SharedSectionCount,
    int ResponseTextIndex);

public static class SecondOpinionAccessRevocationArbitraries
{
    private static readonly string[] SectionPool =
    [
        "diagnoses",
        "lab_results",
        "medications",
        "allergies",
        "vitals"
    ];

    private static readonly string[] ResponseTexts =
    [
        "Recommend follow-up imaging in six weeks.",
        "Unable to provide second opinion without recent lab results.",
        "Continue current treatment plan and monitor symptoms weekly.",
        "Declined due to scheduling conflict with existing caseload.",
        "Patient should seek in-person evaluation for physical examination."
    ];

    public static Arbitrary<SecondOpinionAccessRevocationCase> SecondOpinionAccessRevocationCase() =>
        (from action in Gen.Elements(
                SecondOpinionResponseAction.Accept,
                SecondOpinionResponseAction.Decline)
         from sharedSectionCount in Gen.Choose(1, SectionPool.Length)
         from responseTextIndex in Gen.Choose(0, ResponseTexts.Length - 1)
         select new SecondOpinionAccessRevocationCase(action, sharedSectionCount, responseTextIndex))
        .ToArbitrary();

    public static IReadOnlyList<string> ResolveSharedSections(int sharedSectionCount) =>
        SectionPool.Take(sharedSectionCount).ToArray();

    public static string ResolveResponseText(SecondOpinionAccessRevocationCase input) =>
        ResponseTexts[input.ResponseTextIndex % ResponseTexts.Length];
}
