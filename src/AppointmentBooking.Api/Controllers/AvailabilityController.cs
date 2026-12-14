using AppointmentBooking.Application.Availability;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Provider))]
[Route("api/availability")]
public class AvailabilityController : ControllerBase
{
    private readonly IAvailabilityService _availability;

    public AvailabilityController(IAvailabilityService availability)
    {
        _availability = availability;
    }

    [HttpPost("working-hours")]
    public async Task<ActionResult<WorkingHourResponse>> AddWorkingHour(WorkingHourRequest request)
    {
        return StatusCode(StatusCodes.Status201Created, await _availability.AddWorkingHourAsync(request));
    }

    [HttpGet("working-hours")]
    public async Task<ActionResult<List<WorkingHourResponse>>> GetWorkingHours()
    {
        return Ok(await _availability.GetWorkingHoursAsync());
    }

    [HttpDelete("working-hours/{id:guid}")]
    public async Task<IActionResult> DeleteWorkingHour(Guid id)
    {
        await _availability.DeleteWorkingHourAsync(id);
        return NoContent();
    }

    [HttpPost("blocked-times")]
    public async Task<ActionResult<BlockedTimeResponse>> AddBlockedTime(BlockedTimeRequest request)
    {
        return StatusCode(StatusCodes.Status201Created, await _availability.AddBlockedTimeAsync(request));
    }

    [HttpGet("blocked-times")]
    public async Task<ActionResult<List<BlockedTimeResponse>>> GetBlockedTimes()
    {
        return Ok(await _availability.GetBlockedTimesAsync());
    }

    [HttpDelete("blocked-times/{id:guid}")]
    public async Task<IActionResult> DeleteBlockedTime(Guid id)
    {
        await _availability.DeleteBlockedTimeAsync(id);
        return NoContent();
    }
}