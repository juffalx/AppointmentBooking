using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Persistence;

namespace AppointmentBooking.Infrastructure.Notifications;

public static class NotificationExtensions
{
    public static void Notify(this AppDbContext db, Guid userId, string title, string message)
    {
        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Message = message
        });
    }
}
