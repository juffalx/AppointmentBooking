using System.ComponentModel.DataAnnotations;

namespace AppointmentBooking.Application.Reviews;

public class CreateReviewRequest
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }
}

public record ReviewResponse(Guid Id, Guid AppointmentId, int Rating, string? Comment, DateTime CreatedAt, string CustomerName);

public record ProviderReviewsResponse(double AverageRating, int Count, List<ReviewResponse> Items);
