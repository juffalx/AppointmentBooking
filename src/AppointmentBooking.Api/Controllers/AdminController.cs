using AppointmentBooking.Application.Admin;
using AppointmentBooking.Application.Services;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;

    public AdminController(IAdminService admin)
    {
        _admin = admin;
    }

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserResponse>>> GetUsers(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _admin.GetUsersAsync(page, pageSize));
    }

    [HttpPut("users/{id:guid}/disable")]
    public async Task<ActionResult<AdminUserResponse>> Disable(Guid id)
    {
        return Ok(await _admin.DisableAsync(id));
    }

    [HttpPut("users/{id:guid}/enable")]
    public async Task<ActionResult<AdminUserResponse>> Enable(Guid id)
    {
        return Ok(await _admin.EnableAsync(id));
    }
}
