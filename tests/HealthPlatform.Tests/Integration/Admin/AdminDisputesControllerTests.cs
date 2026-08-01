using System.Security.Claims;
using System.Text.Json;
using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Admin;
using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Domain.Disputes.Events;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Admin;

public sealed class AdminDisputesControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;
    private readonly Guid _adminUserId = Guid.CreateVersion7();

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Dispute_lifecycle_supports_list_notes_close_and_outbox_event()
    {
        var reporterUserId = Guid.CreateVersion7();
        var respondentUserId = Guid.CreateVersion7();
        var controller = CreateController();

        var createResult = await controller.CreateAsync(
            new CreateDisputeRequest
            {
                ReporterUserId = reporterUserId,
                ReporterPartyType = "patient",
                RespondentUserId = respondentUserId,
                RespondentPartyType = "doctor",
                Subject = "Incorrect prescription fee",
                Description = "Patient was billed for a cancelled appointment."
            },
            CancellationToken.None);

        var created = Assert.IsType<DisputeDto>(Assert.IsType<OkObjectResult>(createResult.Result).Value);
        Assert.Equal("open", created.Status);

        var listResult = await controller.ListAsync(status: "open", ct: CancellationToken.None);
        var list = Assert.IsType<DisputeListDto>(Assert.IsType<OkObjectResult>(listResult.Result).Value);
        Assert.Equal(1, list.TotalCount);
        Assert.Equal(created.DisputeId, Assert.Single(list.Items).DisputeId);

        var notesResult = await controller.AddNotesAsync(
            created.DisputeId,
            new AddDisputeResolutionNotesRequest { Notes = "Reviewed payment ledger." },
            CancellationToken.None);
        var withNotes = Assert.IsType<DisputeDto>(Assert.IsType<OkObjectResult>(notesResult.Result).Value);
        Assert.Equal("Reviewed payment ledger.", withNotes.ResolutionNotes);

        var closeResult = await controller.CloseAsync(
            created.DisputeId,
            new CloseDisputeRequest { ClosingNotes = "Refund issued." },
            CancellationToken.None);
        var closed = Assert.IsType<DisputeDto>(Assert.IsType<OkObjectResult>(closeResult.Result).Value);
        Assert.Equal("closed", closed.Status);
        Assert.Equal(_adminUserId, closed.ClosedByAdminUserId);
        Assert.Contains("Refund issued.", closed.ResolutionNotes);

        var outboxEntry = await _host.DbContext.DomainEventOutbox
            .SingleAsync(e => e.EventType == typeof(DisputeClosedDomainEvent).FullName);
        var payload = JsonSerializer.Deserialize<DisputeClosedDomainEvent>(
            outboxEntry.Payload,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(payload);
        Assert.Equal(created.DisputeId, payload.DisputeId);
        Assert.Equal(reporterUserId, payload.ReporterUserId);
        Assert.Equal(respondentUserId, payload.RespondentUserId);
    }

    private AdminDisputesController CreateController()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, _adminUserId.ToString()),
            new Claim(ClaimTypes.Role, "admin")
        ],
            authenticationType: "Test");

        return new AdminDisputesController(_host.Sender)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            }
        };
    }
}
