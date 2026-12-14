namespace AppointmentBooking.Application.Common;

public interface ICurrentUser
{
    Guid UserId { get; }
}