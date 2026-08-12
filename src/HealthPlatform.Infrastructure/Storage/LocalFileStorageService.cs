using HealthPlatform.Application.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string BucketName { get; set; } = "healthplatform-patient-assets";

    public string LocalRootPath { get; set; } = "uploads";

    public int SignedUrlTtlMinutes { get; set; } = 60;

    /// <summary>
    /// Object storage region for data residency. Prefer aligning with
    /// <c>Compliance:DataResidency:ObjectStorageRegion</c> / database region.
    /// </summary>
    public string? Region { get; set; }
}

public sealed class LocalFileStorageService(
    IOptions<StorageOptions> options,
    ILogger<LocalFileStorageService> logger) : IStorageService
{
    private readonly StorageOptions _options = options.Value;

    public async Task<StorageUploadResult> UploadPatientProfilePhotoAsync(
        Guid patientId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => ".jpg"
            };
        }

        var storageKey = $"patients/{patientId}/profile-photo/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadDoctorProfilePhotoAsync(
        Guid doctorId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => ".jpg"
            };
        }

        var storageKey = $"doctors/{doctorId}/profile-photo/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadDoctorCredentialsAsync(
        Guid doctorId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "application/pdf" => ".pdf",
                "image/png" => ".png",
                _ => ".jpg"
            };
        }

        var storageKey = $"doctors/{doctorId}/credentials/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadPharmacyLogoAsync(
        Guid pharmacyId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => ".jpg"
            };
        }

        var storageKey = $"pharmacies/{pharmacyId}/logo/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadTelemedicineSharedFileAsync(
        Guid appointmentId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "application/pdf" => ".pdf",
                "application/msword" => ".doc",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                _ => ".bin"
            };
        }

        var storageKey =
            $"telemedicine/{appointmentId:N}/shared/{Guid.CreateVersion7():N}{extension}";

        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadPaymentReceiptAsync(
        Guid patientId,
        Guid paymentId,
        Stream content,
        CancellationToken ct)
    {
        var storageKey = $"patients/{patientId:N}/receipts/{paymentId:N}.txt";
        return await StoreAsync(storageKey, content, "text/plain", ct);
    }

    public async Task<StorageUploadResult> UploadHealthRecordExportAsync(
        Guid patientId,
        Guid healthRecordId,
        Stream content,
        CancellationToken ct)
    {
        var storageKey =
            $"patients/{patientId:N}/health-records/{healthRecordId:N}/exports/{Guid.CreateVersion7():N}.pdf";
        return await StoreAsync(storageKey, content, "application/pdf", ct);
    }

    public Task<string> GetSignedReadUrlAsync(string storageKey, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var absolutePath = GetAbsolutePath(storageKey);
        return Task.FromResult($"file:///{absolutePath.Replace('\\', '/')}");
    }

    public async Task<StorageUploadResult> UploadLabResultAsync(
        Guid patientId,
        Guid labOrderId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "application/pdf" => ".pdf",
                "image/png" => ".png",
                "image/jpeg" => ".jpg",
                "image/webp" => ".webp",
                _ => ".bin"
            };
        }

        var storageKey =
            $"patients/{patientId:N}/labs/{labOrderId:N}/results/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadRadiologyReportAsync(
        Guid patientId,
        Guid labOrderId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "application/pdf" => ".pdf",
                "text/plain" => ".txt",
                _ => ".bin"
            };
        }

        var storageKey =
            $"patients/{patientId:N}/labs/{labOrderId:N}/radiology/reports/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public async Task<StorageUploadResult> UploadRadiologyImagingFileAsync(
        Guid patientId,
        Guid labOrderId,
        Stream content,
        string contentType,
        string fileName,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/jpeg" => ".jpg",
                "image/webp" => ".webp",
                "application/dicom" => ".dcm",
                _ => ".bin"
            };
        }

        var storageKey =
            $"patients/{patientId:N}/labs/{labOrderId:N}/radiology/images/{Guid.CreateVersion7():N}{extension}";
        return await StoreAsync(storageKey, content, contentType, ct);
    }

    public Task DeleteAsync(string storageKey, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);
        ct.ThrowIfCancellationRequested();

        var absolutePath = GetAbsolutePath(storageKey);
        if (File.Exists(absolutePath))
        {
            File.Delete(absolutePath);
            logger.LogInformation("Deleted file at key {StorageKey}.", storageKey);
        }
        else
        {
            logger.LogDebug("Storage key {StorageKey} was already absent.", storageKey);
        }

        return Task.CompletedTask;
    }

    private async Task<StorageUploadResult> StoreAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken ct)
    {
        var absolutePath = GetAbsolutePath(storageKey);
        var directory = Path.GetDirectoryName(absolutePath)
            ?? throw new InvalidOperationException("Invalid storage path.");

        Directory.CreateDirectory(directory);

        await using var fileStream = File.Create(absolutePath);
        await content.CopyToAsync(fileStream, ct);

        logger.LogInformation("Stored file at key {StorageKey}.", storageKey);
        return new StorageUploadResult(storageKey, contentType);
    }

    private string GetAbsolutePath(string storageKey)
    {
        var root = Path.GetFullPath(_options.LocalRootPath);
        var combined = Path.GetFullPath(Path.Combine(root, storageKey.Replace('/', Path.DirectorySeparatorChar)));

        if (!combined.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Storage key resolves outside the configured root.");
        }

        return combined;
    }
}
