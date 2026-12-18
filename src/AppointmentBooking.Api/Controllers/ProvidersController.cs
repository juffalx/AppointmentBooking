using AppointmentBooking.Application.Providers;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
[Route("api/providers")]
public class ProvidersController : ControllerBase
{
    private readonly IProviderService _providers;

    public ProvidersController(IProviderService providers)
    {
        _providers = providers;
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpGet("me")]
    public async Task<ActionResult<ProviderProfileResponse>> GetMine()
    {
        return Ok(await _providers.GetMineAsync());
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPut("me")]
    public async Task<ActionResult<ProviderProfileResponse>> UpdateMine(UpdateProviderProfileRequest request)
    {
        return Ok(await _providers.UpdateMineAsync(request));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProviderProfileResponse>> GetById(Guid id)
    {
        return Ok(await _providers.GetByIdAsync(id));
    }
}
