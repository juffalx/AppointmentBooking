namespace AppointmentBooking.Domain.Entities;

public class WorkingHour
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public ProviderProfile? Provider { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}