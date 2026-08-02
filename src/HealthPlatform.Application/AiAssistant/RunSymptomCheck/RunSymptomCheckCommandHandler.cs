using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using HealthPlatform.Application.Search;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.AiAssistant.RunSymptomCheck;

public sealed class RunSymptomCheckCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IAiServiceClient aiServiceClient,
    ISearchService searchService,
    IAiInteractionLogRepository interactionLogRepository,
    ICrisisProtocolService crisisProtocolService,
    TimeProvider timeProvider,
    ILogger<RunSymptomCheckCommandHandler> logger)
    : IRequestHandler<RunSymptomCheckCommand, SymptomCheckResultDto>
{
    public async Task<SymptomCheckResultDto> Handle(RunSymptomCheckCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var normalized = NormalizeInput(request);

        var crisisProtocol = await crisisProtocolService.TryTriggerAsync(
            patient.Id,
            BuildCrisisInputText(normalized),
            CrisisProtocolInputSource.AiAssistant,
            ct);

        var analysis = await aiServiceClient.AnalyzeSymptomsAsync(
            new AiSymptomCheckRequest(
                patient.Id,
                normalized.Symptoms,
                normalized.SymptomText,
                normalized.VoiceTranscript,
                request.InputModality,
                normalized.Language),
            ct);

        var recommendedDoctors = await SearchDoctorsAsync(analysis.RecommendedSpecialists, ct);
        var log = await PersistInteractionAsync(
            patient.Id,
            request.InputModality,
            normalized,
            analysis,
            recommendedDoctors,
            ct);

        logger.LogInformation(
            "Symptom check completed for patient {PatientId} interaction {InteractionId} language {Language}.",
            patient.Id,
            log.Id,
            analysis.Language);

        return new SymptomCheckResultDto(
            log.Id,
            analysis.PossibleConditions,
            analysis.RecommendedSpecialists,
            recommendedDoctors,
            analysis.Disclaimer,
            analysis.Language,
            crisisProtocol);
    }

    private async Task<AiInteractionLogDto> PersistInteractionAsync(
        Guid patientId,
        AiInputModality modality,
        NormalizedSymptomInput normalized,
        AiSymptomCheckResponse analysis,
        IReadOnlyList<RecommendedDoctorDto> recommendedDoctors,
        CancellationToken ct)
    {
        return await interactionLogRepository.AddAsync(
            new AiInteractionLogCreateModel(
                patientId,
                AiAssistantPolicies.InteractionTypeSymptomCheck,
                modality.ToString().ToLowerInvariant(),
                analysis.Language,
                normalized.Symptoms,
                normalized.SymptomText,
                normalized.VoiceTranscript,
                analysis.PossibleConditions,
                analysis.RecommendedSpecialists,
                recommendedDoctors.Select(doctor => doctor.DoctorId).ToList(),
                analysis.Disclaimer,
                timeProvider.GetUtcNow().UtcDateTime),
            ct);
    }

    private async Task<IReadOnlyList<RecommendedDoctorDto>> SearchDoctorsAsync(
        IReadOnlyList<RecommendedSpecialistDto> specialists,
        CancellationToken ct)
    {
        var results = new List<RecommendedDoctorDto>();
        var seenDoctorIds = new HashSet<Guid>();

        foreach (var specialist in specialists.Take(AiAssistantPolicies.MaxSpecialtiesForDoctorSearch))
        {
            var page = await searchService.SearchDoctorsAsync(
                new DoctorSearchCriteria(
                    specialist.Specialty,
                    MinRating: null,
                    MinFee: null,
                    MaxFee: null,
                    HasAvailability: null,
                    PatientLatitude: null,
                    PatientLongitude: null,
                    Page: 1,
                    PageSize: AiAssistantPolicies.DoctorsPerSpecialty),
                ct);

            AppendUniqueDoctors(page.Results, results, seenDoctorIds);
        }

        return results;
    }

    private static void AppendUniqueDoctors(
        IReadOnlyList<DoctorSearchMatchDto> matches,
        List<RecommendedDoctorDto> results,
        HashSet<Guid> seenDoctorIds)
    {
        foreach (var match in matches)
        {
            if (!seenDoctorIds.Add(match.DoctorId))
            {
                continue;
            }

            results.Add(new RecommendedDoctorDto(
                match.DoctorId,
                match.Name,
                match.Specialty,
                match.AverageRating,
                match.TotalReviews,
                match.VirtualFee,
                match.PhysicalFee,
                match.DistanceKilometers));
        }
    }

    private static string BuildCrisisInputText(NormalizedSymptomInput normalized)
    {
        var parts = new List<string>();
        parts.AddRange(normalized.Symptoms);
        if (!string.IsNullOrWhiteSpace(normalized.SymptomText))
        {
            parts.Add(normalized.SymptomText);
        }

        if (!string.IsNullOrWhiteSpace(normalized.VoiceTranscript))
        {
            parts.Add(normalized.VoiceTranscript);
        }

        return string.Join(' ', parts);
    }

    private static NormalizedSymptomInput NormalizeInput(RunSymptomCheckCommand request)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? AiAssistantPolicies.DefaultLanguage
            : request.Language.Trim();

        var symptoms = request.Symptoms
            .Where(symptom => !string.IsNullOrWhiteSpace(symptom))
            .Select(symptom => symptom.Trim())
            .ToList();

        var symptomText = string.IsNullOrWhiteSpace(request.SymptomText) ? null : request.SymptomText.Trim();
        var voiceTranscript = string.IsNullOrWhiteSpace(request.VoiceTranscript)
            ? null
            : request.VoiceTranscript.Trim();

        return new NormalizedSymptomInput(symptoms, symptomText, voiceTranscript, language);
    }

    private async Task<Domain.Identity.Patient> ResolvePatientAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(
                AiAssistantErrorCodes.PatientNotFound,
                "Patient profile was not found.");
    }

    private sealed record NormalizedSymptomInput(
        IReadOnlyList<string> Symptoms,
        string? SymptomText,
        string? VoiceTranscript,
        string Language);
}
