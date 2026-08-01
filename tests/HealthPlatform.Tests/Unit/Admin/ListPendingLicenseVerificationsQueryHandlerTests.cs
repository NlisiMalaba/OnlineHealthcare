using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Application.Admin.LicenseVerifications.ListPendingLicenseVerifications;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class ListPendingLicenseVerificationsQueryHandlerTests
{
    [Fact]
    public async Task Handle_maps_repository_page_to_dto()
    {
        var queuedAt = new DateTime(2026, 7, 30, 9, 0, 0, DateTimeKind.Utc);
        var registeredAt = new DateTime(2026, 7, 30, 8, 55, 0, DateTimeKind.Utc);
        var repository = new Mock<IAdminLicenseVerificationQueueReadRepository>();
        repository
            .Setup(r => r.ListPendingAsync(1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                (IReadOnlyList<PendingLicenseVerificationReadModel>)
                [
                    new PendingLicenseVerificationReadModel(
                        Guid.CreateVersion7(),
                        Guid.CreateVersion7(),
                        Guid.CreateVersion7(),
                        "Dr. Tendai Moyo",
                        "HPCZ-12345",
                        "General Practice",
                        8,
                        "doctor@example.com",
                        "+263771234567",
                        "12 Samora Machel Ave, Harare",
                        "credentials/doc-1.pdf",
                        "pending",
                        queuedAt,
                        registeredAt)
                ],
                1));

        var handler = new ListPendingLicenseVerificationsQueryHandler(repository.Object);

        var result = await handler.Handle(
            new ListPendingLicenseVerificationsQuery(),
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal("Dr. Tendai Moyo", result.Items[0].FullName);
        Assert.Equal("HPCZ-12345", result.Items[0].LicenseNumber);
        Assert.Equal("pending", result.Items[0].VerificationStatus);
        Assert.Equal(queuedAt, result.Items[0].QueuedAtUtc);
        repository.Verify(r => r.ListPendingAsync(1, 20, It.IsAny<CancellationToken>()), Times.Once);
    }
}
