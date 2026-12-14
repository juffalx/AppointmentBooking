using AppointmentBooking.Domain.Enums;

namespace AppointmentBooking.Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProviderId { get; set; }
    public ProviderProfile? Provider { get; set; }
    public Guid ServiceId { get; set; }
    public Service? Service { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? Notes { get; set; }
}

// CustomerId is እና
// UserId: የተጠቀምነው Guid ነው ምክንያቱም የዳታቤዙ ስኬማ ላይ ስንሰራ ከ infrastractuር ጋር ስለምናያይዘው ነው