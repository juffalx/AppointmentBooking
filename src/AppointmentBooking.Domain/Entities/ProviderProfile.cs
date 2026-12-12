// provide ያለው ፕሮፋይሉን ነው ካልስ ምንሰራው 
// ለ category int Id ነው የተጠቀምነው ለዚ ግን Guid ነው ምንጠቀመው ምክንያቱም የፕሮቭይደሩ አይዲ በቀላሉ ሚገመት መሆን የለበትም
namespace AppointmentBooking.Domain.Entities;

public class ProviderProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string? Bio { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;

    public List<Service> Services { get; set; } = new();
    public List<WorkingHour> WorkingHours { get; set; } = new();
    public List<BlockedTime> BlockedTimes { get; set; } = new();
}