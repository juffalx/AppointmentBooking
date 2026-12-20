namespace AppointmentBooking.Application.Reviews;

public interface IReviewService
{
    Task<ReviewResponse> CreateAsync(Guid appointmentId, CreateReviewRequest request);
    Task<ProviderReviewsResponse> GetForProviderAsync(Guid providerId);
}
