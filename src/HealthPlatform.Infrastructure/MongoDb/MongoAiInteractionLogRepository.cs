using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Infrastructure.MongoDb.Documents;
using MongoDB.Driver;

namespace HealthPlatform.Infrastructure.MongoDb;

public sealed class MongoAiInteractionLogRepository(IMongoDatabase database) : IAiInteractionLogRepository
{
    private const string CollectionName = "ai_interaction_logs";

    private IMongoCollection<AiInteractionLogDocument> Collection =>
        database.GetCollection<AiInteractionLogDocument>(CollectionName);

    public async Task<AiInteractionLogDto> AddAsync(AiInteractionLogCreateModel entry, CancellationToken ct)
    {
        var document = AiInteractionLogDocumentMapper.ToDocument(entry);
        await Collection.InsertOneAsync(document, cancellationToken: ct);
        return AiInteractionLogDocumentMapper.ToDto(document);
    }

    public async Task<IReadOnlyList<AiInteractionLogDto>> ListByPatientIdAsync(
        Guid patientId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken ct)
    {
        var filterBuilder = Builders<AiInteractionLogDocument>.Filter;
        var filters = new List<FilterDefinition<AiInteractionLogDocument>>
        {
            filterBuilder.Eq(log => log.PatientId, patientId),
            filterBuilder.Eq(log => log.IsDeleted, false)
        };

        if (fromUtc.HasValue)
        {
            filters.Add(filterBuilder.Gte(log => log.CreatedAtUtc, fromUtc.Value));
        }

        if (toUtc.HasValue)
        {
            filters.Add(filterBuilder.Lte(log => log.CreatedAtUtc, toUtc.Value));
        }

        var documents = await Collection
            .Find(filterBuilder.And(filters))
            .SortByDescending(log => log.CreatedAtUtc)
            .ToListAsync(ct);

        return documents.ConvertAll(AiInteractionLogDocumentMapper.ToDto);
    }
}
