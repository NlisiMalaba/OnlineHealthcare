using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HealthPlatform.Infrastructure.MongoDb.Documents;

public sealed class AiInteractionLogDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    public Guid PatientId { get; set; }

    public string InteractionType { get; set; } = string.Empty;

    public string InputModality { get; set; } = string.Empty;

    public string Language { get; set; } = "en";

    public List<string> Symptoms { get; set; } = [];

    public string? SymptomText { get; set; }

    public string? VoiceTranscript { get; set; }

    public List<AiConditionDocument> PossibleConditions { get; set; } = [];

    public List<AiSpecialistDocument> RecommendedSpecialists { get; set; } = [];

    public List<Guid> RecommendedDoctorIds { get; set; } = [];

    public string Disclaimer { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }
}

public sealed class AiConditionDocument
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public double Confidence { get; set; }
}

public sealed class AiSpecialistDocument
{
    public string Specialty { get; set; } = string.Empty;

    public string Reason { get; set; } = string.Empty;
}
