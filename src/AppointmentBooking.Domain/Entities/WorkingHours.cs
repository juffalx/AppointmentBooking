namespace AppointmentBooking.Domain.Entities;

public class WorkingHours
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public int CategoryId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}