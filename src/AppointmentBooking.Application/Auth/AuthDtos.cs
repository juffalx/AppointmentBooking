using AppointmentBooking.Domain.Enums;

namespace AppointmentBooking.Application.Auth;

public record RegisterRequest(string FullName, string Email, string Password, UserRole Role);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, DateTime ExpiresAt, string Role);
public record RegisterResponse(Guid UserId, string Email, string Role);