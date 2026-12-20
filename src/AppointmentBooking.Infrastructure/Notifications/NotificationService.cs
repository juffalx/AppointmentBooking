using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Notifications;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Notifications;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public NotificationService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<List<NotificationResponse>> GetMineAsync(bool unreadOnly)
    {
        var userId = _currentUser.UserId;
        var query = _db.Notifications.Where(n => n.UserId == userId);
        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .Select(n => new NotificationResponse(n.Id, n.Title, n.Message, n.IsRead, n.CreatedAt))
            .ToListAsync();
    }

    public async Task MarkReadAsync(Guid id)
    {
        var userId = _currentUser.UserId;
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notification == null)
            throw new AppException("Notification not found.", 404);

        notification.IsRead = true;
        await _db.SaveChangesAsync();
    }

    public async Task MarkAllReadAsync()
    {
        var userId = _currentUser.UserId;
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var notification in unread)
            notification.IsRead = true;
        await _db.SaveChangesAsync();
    }
}
