namespace AppointmentBooking.Application.Availability;

public record WorkingHourRequest(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
public record WorkingHourResponse(Guid Id, DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
public record BlockedTimeRequest(DateTime StartUtc, DateTime EndUtc, string? Reason);
public record BlockedTimeResponse(Guid Id, DateTime StartUtc, DateTime EndUtc, string? Reason);