namespace HealthPlatform.Application.DoctorDashboard;

public sealed record DoctorAnalyticsCsvExportDto(
    byte[] Content,
    string FileName,
    string ContentType = DoctorDashboardPolicies.CsvContentType);
