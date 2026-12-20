using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Reviews;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Notifications;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Reviews;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ReviewService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<ReviewResponse> CreateAsync(Guid appointmentId, CreateReviewRequest request)
    {
        var userId = _currentUser.UserId;
        var appointment = await _db.Appointments.Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CustomerId == userId);
        if (appointment == null)
            throw new AppException("Appointment not found.", 404);

        if (appointment.Status != AppointmentStatus.Completed)
            throw new AppException("You can review only completed appointments.", 409);

        if (await _db.Reviews.AnyAsync(r => r.AppointmentId == appointmentId))
            throw new AppException("You already reviewed this appointment.", 409);

        var review = new Review
        {
            Id = Guid.NewGuid(),
            AppointmentId = appointmentId,
            Rating = request.Rating,
            Comment = request.Comment
        };
        _db.Reviews.Add(review);

        var provider = await _db.ProviderProfiles.FirstAsync(p => p.Id == appointment.ProviderId);
        _db.Notify(provider.UserId, "New review", $"{request.Rating} star(s) for {appointment.Service!.Name}.");

        await _db.SaveChangesAsync();

        var name = await _db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync();
        return new ReviewResponse(review.Id, review.AppointmentId, review.Rating, review.Comment,
            review.CreatedAt, name ?? "Customer");
    }

    public async Task<ProviderReviewsResponse> GetForProviderAsync(Guid providerId)
    {
        if (!await _db.ProviderProfiles.AnyAsync(p => p.Id == providerId))
            throw new AppException("Provider not found.", 404);

        var rows = await (
            from r in _db.Reviews
            join a in _db.Appointments on r.AppointmentId equals a.Id
            where a.ProviderId == providerId
            orderby r.CreatedAt descending
            select new { r.Id, r.AppointmentId, r.Rating, r.Comment, r.CreatedAt, a.CustomerId }
        ).ToListAsync();

        var customerIds = rows.Select(x => x.CustomerId).Distinct().ToList();
        var names = await _db.Users
            .Where(u => customerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);

        var items = rows.Select(x => new ReviewResponse(
            x.Id, x.AppointmentId, x.Rating, x.Comment, x.CreatedAt,
            names.TryGetValue(x.CustomerId, out var name) ? name : "Customer")).ToList();

        var average = items.Count == 0 ? 0 : Math.Round(items.Average(i => i.Rating), 1);
        return new ProviderReviewsResponse(average, items.Count, items);
    }
}
