namespace AppointmentBooking.Application.Appointments;

public record SlotResponse(DateTime StartUtc, DateTime EndUtc, string LocalStart);

public class BookAppointmentRequest
{
    public Guid ServiceId { get; set; }
    public DateTime StartUtc { get; set; }
    public string? Notes { get; set; }
}

public record AppointmentResponse(
    Guid Id, Guid ServiceId, string ServiceName,
    Guid ProviderId, string ProviderName, Guid CustomerId,
    DateTime StartUtc, DateTime EndUtc, string Status, string? Notes);