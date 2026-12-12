namespace AppointmentBooking.Domain.Entities;

public class Service
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public ProviderProfile? Provider { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}