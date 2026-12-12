namespace AppointmentBooking.Domain.Entities;

public class BlockedTime
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public ProviderProfile? Provider { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public string? Reason { get; set; }
}