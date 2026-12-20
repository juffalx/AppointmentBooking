namespace AppointmentBooking.Application.Admin;

public record AdminUserResponse(Guid Id, string Email, string FullName, string Role, bool IsDisabled, DateTime CreatedAt);
