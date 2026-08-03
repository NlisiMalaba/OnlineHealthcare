using HealthPlatform.API.Mapping;
using HealthPlatform.API.Requests.Appointments;
using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Appointments.AvailabilitySlots;
using HealthPlatform.Application.Appointments.BookAppointment;
using HealthPlatform.Application.Appointments.CancelAppointment;
using HealthPlatform.Application.Appointments.ListPatientAppointments;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/appointments")]
public sealed class AppointmentsController(ISender sender) : ControllerBase
{
    [HttpGet("bookings")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(IReadOnlyList<PatientAppointmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PatientAppointmentDto>>> ListAsync(CancellationToken ct) =>
        Ok(await sender.Send(new ListPatientAppointmentsQuery(), ct));

    [HttpPost("bookings")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(BookAppointmentDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<BookAppointmentDto>> BookAsync(
        [FromBody] BookAppointmentRequest request,
        CancellationToken ct)
    {
        var response = await sender.Send(BookAppointmentCommandMapper.ToCommand(request), ct);
        return Created($"/api/v1/appointments/bookings/{response.AppointmentId}", response);
    }

    [HttpPost("bookings/{appointmentId:guid}/cancel")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(CancelAppointmentDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CancelAppointmentDto>> CancelAsync(
        Guid appointmentId,
        [FromBody] CancelAppointmentRequest? request,
        CancellationToken ct) =>
        Ok(await sender.Send(
            new CancelAppointmentCommand(appointmentId, request?.Reason),
            ct));

    [HttpGet("doctors/{doctorId:guid}/availability-slots")]
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    [ProducesResponseType(typeof(IReadOnlyList<DoctorAvailabilitySlotDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DoctorAvailabilitySlotDto>>> ListDoctorSlotsAsync(
        Guid doctorId,
        CancellationToken ct) =>
        Ok(await sender.Send(new ListPublicDoctorAvailabilitySlotsQuery(doctorId), ct));
}
