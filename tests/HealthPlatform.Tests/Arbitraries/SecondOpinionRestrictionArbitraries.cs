using FsCheck;
using HealthPlatform.Application.SecondOpinions;

namespace HealthPlatform.Tests.Arbitraries;

public enum SecondOpinionRestrictedOperationKind
{
    IssuePrescription = 0,
    CancelPrescription = 1,
    CreateHealthRecordEntry = 2,
    UpdateHealthRecordEntry = 3,
    DeleteHealthRecordEntry = 4,
    AssignCarePlan = 5,
    CreateDoctorLabOrder = 6
}

public sealed record SecondOpinionRestrictionCase(
    SecondOpinionRestrictedOperationKind Operation,
    int SharedSectionCount);

public static class SecondOpinionRestrictionArbitraries
{
    private static readonly string[] SectionPool =
    [
        "diagnoses",
        "lab_results",
        "medications",
        "allergies",
        "vitals"
    ];

    public static Arbitrary<SecondOpinionRestrictionCase> SecondOpinionRestrictionCase() =>
        (from operation in Gen.Elements(
                SecondOpinionRestrictedOperationKind.IssuePrescription,
                SecondOpinionRestrictedOperationKind.CancelPrescription,
                SecondOpinionRestrictedOperationKind.CreateHealthRecordEntry,
                SecondOpinionRestrictedOperationKind.UpdateHealthRecordEntry,
                SecondOpinionRestrictedOperationKind.DeleteHealthRecordEntry,
                SecondOpinionRestrictedOperationKind.AssignCarePlan,
                SecondOpinionRestrictedOperationKind.CreateDoctorLabOrder)
         from sharedSectionCount in Gen.Choose(1, SectionPool.Length)
         select new SecondOpinionRestrictionCase(operation, sharedSectionCount))
        .ToArbitrary();

    public static IReadOnlyList<string> ResolveSharedSections(int sharedSectionCount) =>
        SectionPool.Take(sharedSectionCount).ToArray();

    public static string MapOperation(SecondOpinionRestrictedOperationKind operation) =>
        operation switch
        {
            SecondOpinionRestrictedOperationKind.IssuePrescription =>
                SecondOpinionRestrictionOperations.IssuePrescription,
            SecondOpinionRestrictedOperationKind.CancelPrescription =>
                SecondOpinionRestrictionOperations.CancelPrescription,
            SecondOpinionRestrictedOperationKind.CreateHealthRecordEntry =>
                SecondOpinionRestrictionOperations.CreateHealthRecordEntry,
            SecondOpinionRestrictedOperationKind.UpdateHealthRecordEntry =>
                SecondOpinionRestrictionOperations.UpdateHealthRecordEntry,
            SecondOpinionRestrictedOperationKind.DeleteHealthRecordEntry =>
                SecondOpinionRestrictionOperations.DeleteHealthRecordEntry,
            SecondOpinionRestrictedOperationKind.AssignCarePlan =>
                SecondOpinionRestrictionOperations.AssignCarePlan,
            SecondOpinionRestrictedOperationKind.CreateDoctorLabOrder =>
                SecondOpinionRestrictionOperations.CreateDoctorLabOrder,
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null)
        };
}
