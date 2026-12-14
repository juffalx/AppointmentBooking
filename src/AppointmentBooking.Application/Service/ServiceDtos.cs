using System.ComponentModel.DataAnnotations;

namespace AppointmentBooking.Application.Services;

public class CreateServiceRequest
{
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(5, 480)]
    public int DurationMinutes { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }
}

public class UpdateServiceRequest : CreateServiceRequest
{
    public bool IsActive { get; set; } = true;
}

public record ServiceResponse(
    Guid Id, Guid ProviderId, string ProviderName,
    int CategoryId, string CategoryName,
    string Name, int DurationMinutes, decimal Price, bool IsActive);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int Total);