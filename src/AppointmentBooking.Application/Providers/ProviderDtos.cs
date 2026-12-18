using System.ComponentModel.DataAnnotations;

namespace AppointmentBooking.Application.Providers;

public record ProviderProfileResponse(Guid Id, string BusinessName, string? Bio, string TimeZone);

public class UpdateProviderProfileRequest
{
    [Required, StringLength(150)]
    public string BusinessName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Bio { get; set; }

    [Required, StringLength(100)]
    public string TimeZone { get; set; } = string.Empty;
}
