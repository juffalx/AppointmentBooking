namespace AppointmentBooking.Application.Notifications;

public interface INotificationService
{
    Task<List<NotificationResponse>> GetMineAsync(bool unreadOnly);
    Task MarkReadAsync(Guid id);
    Task MarkAllReadAsync();
}
