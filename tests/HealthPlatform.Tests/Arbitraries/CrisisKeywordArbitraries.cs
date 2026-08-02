using FsCheck;
using HealthPlatform.Domain.MentalHealth;

namespace HealthPlatform.Tests.Arbitraries;

public enum CrisisInputChannel
{
    MoodLog = 0,
    AiAssistant = 1
}

public sealed record EmergencyKeywordDetectionCase(
    string InputText,
    bool ContainsCrisisKeyword,
    CrisisInputChannel Channel);

public static class CrisisKeywordArbitraries
{
    private static readonly string[] SafePhrases =
    [
        "Feeling tired but okay",
        "Had a stressful day at work",
        "Slight headache after lunch",
        "Feeling calm and rested",
        "Need help booking an appointment"
    ];

    public static Arbitrary<EmergencyKeywordDetectionCase> EmergencyKeywordDetectionCase() =>
        Gen.OneOf(CrisisCase(), SafeCase()).ToArbitrary();

    private static Gen<EmergencyKeywordDetectionCase> CrisisCase() =>
        from keyword in Gen.Elements(CrisisKeywordPolicies.Keywords)
        from prefix in Gen.Elements("", "Today I feel ", "I keep thinking I ", "Lately ")
        from suffix in Gen.Elements("", ".", " and I need help", " right now")
        from channel in Gen.Elements(CrisisInputChannel.MoodLog, CrisisInputChannel.AiAssistant)
        select new EmergencyKeywordDetectionCase(
            $"{prefix}{keyword}{suffix}",
            ContainsCrisisKeyword: true,
            channel);

    private static Gen<EmergencyKeywordDetectionCase> SafeCase() =>
        from phrase in Gen.Elements(SafePhrases)
        from channel in Gen.Elements(CrisisInputChannel.MoodLog, CrisisInputChannel.AiAssistant)
        select new EmergencyKeywordDetectionCase(
            phrase,
            ContainsCrisisKeyword: false,
            channel);
}
