using AppointmentBooking.Application.Services;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly IServiceCatalog _services;

    public ServicesController(IServiceCatalog services)
    {
        _services = services;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ServiceResponse>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(await _services.GetPublicAsync(categoryId, page, pageSize));
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpGet("mine")]
    public async Task<ActionResult<List<ServiceResponse>>> GetMine()
    {
        return Ok(await _services.GetMineAsync());
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> Create(CreateServiceRequest request)
    {
        var result = await _services.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> Update(Guid id, UpdateServiceRequest request)
    {
        return Ok(await _services.UpdateAsync(id, request));
    }

    [Authorize(Roles = nameof(UserRole.Provider))]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _services.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> GetById(Guid id)
    {
        return Ok(await _services.GetByIdAsync(id));
    }
}