using AppointmentBooking.Application.Reviews;
using AppointmentBooking.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBooking.Api.Controllers;

[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [Authorize(Roles = nameof(UserRole.Customer))]
    [HttpPost("api/appointments/{appointmentId:guid}/review")]
    public async Task<ActionResult<ReviewResponse>> Create(Guid appointmentId, CreateReviewRequest request)
    {
        var result = await _reviews.CreateAsync(appointmentId, request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("api/providers/{providerId:guid}/reviews")]
    public async Task<ActionResult<ProviderReviewsResponse>> GetForProvider(Guid providerId)
    {
        return Ok(await _reviews.GetForProviderAsync(providerId));
    }
}
