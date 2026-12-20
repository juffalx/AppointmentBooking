using AppointmentBooking.Application.Appointments;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
[Route("api")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    [HttpGet("services/{serviceId:guid}/slots")]
    public async Task<ActionResult<List<SlotResponse>>> GetSlots(Guid serviceId, [FromQuery] DateOnly date)
    {
        if (date == default)
            return BadRequest(new { error = "date is required, for example 2026-12-21." });

        return Ok(await _appointments.GetSlotsAsync(serviceId, date));
    }

    [Authorize(Roles = nameof(UserRole.Customer))]
    [HttpPost("appointments")]
    public async Task<ActionResult<AppointmentResponse>> Book(BookAppointmentRequest request)
    {
        return StatusCode(StatusCodes.Status201Created, await _appointments.BookAsync(request));
    }

    [Authorize]
    [HttpGet("appointments/mine")]
    public async Task<ActionResult<List<AppointmentResponse>>> GetMine()
    {
        return Ok(await _appointments.GetMineAsync());
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPut("appointments/{id:guid}/confirm")]
    public async Task<ActionResult<AppointmentResponse>> Confirm(Guid id)
    {
        return Ok(await _appointments.ConfirmAsync(id));
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPut("appointments/{id:guid}/reject")]
    public async Task<ActionResult<AppointmentResponse>> Reject(Guid id)
    {
        return Ok(await _appointments.RejectAsync(id));
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPut("appointments/{id:guid}/complete")]
    public async Task<ActionResult<AppointmentResponse>> Complete(Guid id)
    {
        return Ok(await _appointments.CompleteAsync(id));
    }

    [Authorize]
    [HttpPut("appointments/{id:guid}/cancel")]
    public async Task<ActionResult<AppointmentResponse>> Cancel(Guid id)
    {
        return Ok(await _appointments.CancelAsync(id));
    }
}
