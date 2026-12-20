using AppointmentBooking.Application.Appointments;
using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Persistence;
using AppointmentBooking.Infrastructure.Notifications;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Appointments;

public class AppointmentService : IAppointmentService
{
    private const int SlotStepMinutes = 30;

    private static readonly AppointmentStatus[] ActiveStatuses =
        { AppointmentStatus.Pending, AppointmentStatus.Confirmed };

    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AppointmentService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<List<SlotResponse>> GetSlotsAsync(Guid serviceId, DateOnly date)
    {
        var service = await _db.Services.Include(s => s.Provider)
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);
        if (service == null)
            throw new AppException("Service not found.", 404);

        return await BuildSlotsAsync(service, date);
    }

    public async Task<AppointmentResponse> BookAsync(BookAppointmentRequest request)
    {
        if (request.StartUtc.Kind != DateTimeKind.Utc)
            throw new AppException("StartUtc must be in UTC, for example 2026-12-21T06:00:00Z.");

        var service = await _db.Services.Include(s => s.Provider)
            .FirstOrDefaultAsync(s => s.Id == request.ServiceId && s.IsActive);
        if (service == null)
            throw new AppException("Service not found.", 404);

        var provider = service.Provider!;
        var customerId = _currentUser.UserId;

        var zone = TimeZoneInfo.FindSystemTimeZoneById(provider.TimeZone);
        var localDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(request.StartUtc, zone));

        await using var tx = await _db.Database.BeginTransactionAsync();
        await _db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtext({provider.Id.ToString()}))");

        var slots = await BuildSlotsAsync(service, localDate);
        if (!slots.Any(s => s.StartUtc == request.StartUtc))
            throw new AppException("This time is not available.", 409);

        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            ProviderId = provider.Id,
            ServiceId = service.Id,
            StartUtc = request.StartUtc,
            EndUtc = request.StartUtc.AddMinutes(service.DurationMinutes),
            Status = AppointmentStatus.Pending,
            Notes = request.Notes
        };

        _db.Appointments.Add(appointment);
        _db.Notify(provider.UserId, "New booking request", $"{service.Name} on {request.StartUtc:yyyy-MM-dd HH:mm} UTC.");
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ToResponse(appointment, service.Name, provider.BusinessName);
    }

    public async Task<List<AppointmentResponse>> GetMineAsync()
    {
        var userId = _currentUser.UserId;
        var profile = await _db.ProviderProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

        var query = _db.Appointments.Include(a => a.Service).Include(a => a.Provider).AsQueryable();
        query = profile != null
            ? query.Where(a => a.ProviderId == profile.Id)
            : query.Where(a => a.CustomerId == userId);

        var list = await query.OrderByDescending(a => a.StartUtc).ToListAsync();
        return list.Select(a => ToResponse(a, a.Service!.Name, a.Provider!.BusinessName)).ToList();
    }

    public Task<AppointmentResponse> ConfirmAsync(Guid id)
    {
        return ChangeStatusAsync(id, new[] { AppointmentStatus.Pending }, AppointmentStatus.Confirmed, true);
    }

    public Task<AppointmentResponse> RejectAsync(Guid id)
    {
        return ChangeStatusAsync(id, new[] { AppointmentStatus.Pending }, AppointmentStatus.Rejected, true);
    }

    public Task<AppointmentResponse> CancelAsync(Guid id)
    {
        return ChangeStatusAsync(id, ActiveStatuses, AppointmentStatus.Cancelled, false);
    }

    public Task<AppointmentResponse> CompleteAsync(Guid id)
    {
        return ChangeStatusAsync(id, new[] { AppointmentStatus.Confirmed }, AppointmentStatus.Completed, true);
    }

    private async Task<AppointmentResponse> ChangeStatusAsync(
        Guid id, AppointmentStatus[] allowedFrom, AppointmentStatus to, bool providerOnly)
    {
        var userId = _currentUser.UserId;
        var appointment = await _db.Appointments
            .Include(a => a.Service).Include(a => a.Provider)
            .FirstOrDefaultAsync(a => a.Id == id);

        var isProvider = appointment != null && appointment.Provider!.UserId == userId;
        var isCustomer = appointment != null && appointment.CustomerId == userId;
        var allowed = providerOnly ? isProvider : (isProvider || isCustomer);
        if (appointment == null || !allowed)
            throw new AppException("Appointment not found.", 404);

        if (!allowedFrom.Contains(appointment.Status))
            throw new AppException($"Cannot change status from {appointment.Status} to {to}.", 409);

        if (to == AppointmentStatus.Completed && appointment.EndUtc > DateTime.UtcNow)
            throw new AppException("The appointment has not ended yet.", 409);

        appointment.Status = to;

        var notifyUserId = isProvider ? appointment.CustomerId : appointment.Provider!.UserId;
        _db.Notify(notifyUserId, $"Appointment {to.ToString().ToLower()}",
            $"{appointment.Service!.Name} on {appointment.StartUtc:yyyy-MM-dd HH:mm} UTC is now {to}.");
        await _db.SaveChangesAsync();
        return ToResponse(appointment, appointment.Service!.Name, appointment.Provider!.BusinessName);
    }

    private async Task<List<SlotResponse>> BuildSlotsAsync(Service service, DateOnly date)
    {
        var provider = service.Provider!;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(provider.TimeZone);
        var duration = TimeSpan.FromMinutes(service.DurationMinutes);
        var day = date.DayOfWeek;

        var periods = await _db.WorkingHours
            .Where(w => w.ProviderId == provider.Id && w.DayOfWeek == day)
            .OrderBy(w => w.StartTime)
            .ToListAsync();

        var dayStartUtc = ToUtc(date, TimeOnly.MinValue, zone);
        var dayEndUtc = ToUtc(date.AddDays(1), TimeOnly.MinValue, zone);

        var blocked = await _db.BlockedTimes
            .Where(b => b.ProviderId == provider.Id && b.StartUtc < dayEndUtc && dayStartUtc < b.EndUtc)
            .ToListAsync();

        var booked = await _db.Appointments
            .Where(a => a.ProviderId == provider.Id && ActiveStatuses.Contains(a.Status)
                && a.StartUtc < dayEndUtc && dayStartUtc < a.EndUtc)
            .ToListAsync();

        var now = DateTime.UtcNow;
        var slots = new List<SlotResponse>();

        foreach (var period in periods)
        {
            var cursor = period.StartTime.ToTimeSpan();
            var periodEnd = period.EndTime.ToTimeSpan();

            while (cursor + duration <= periodEnd)
            {
                var startUtc = ToUtc(date, TimeOnly.FromTimeSpan(cursor), zone);
                var endUtc = startUtc + duration;

                var isFree = startUtc > now
                    && !blocked.Any(b => b.StartUtc < endUtc && startUtc < b.EndUtc)
                    && !booked.Any(a => a.StartUtc < endUtc && startUtc < a.EndUtc);

                if (isFree)
                    slots.Add(new SlotResponse(startUtc, endUtc, TimeOnly.FromTimeSpan(cursor).ToString("HH:mm")));

                cursor += TimeSpan.FromMinutes(SlotStepMinutes);
            }
        }

        return slots;
    }

    private static DateTime ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo zone)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    private static AppointmentResponse ToResponse(Appointment a, string serviceName, string providerName)
    {
        return new AppointmentResponse(a.Id, a.ServiceId, serviceName, a.ProviderId, providerName,
            a.CustomerId, a.StartUtc, a.EndUtc, a.Status.ToString(), a.Notes);
    }
}
