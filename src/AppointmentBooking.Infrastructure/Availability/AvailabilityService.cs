using AppointmentBooking.Application.Availability;
using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Availability;

public class AvailabilityService : IAvailabilityService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AvailabilityService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private async Task<ProviderProfile> GetMyProfileAsync()
    {
        var userId = _currentUser.UserId;
        var profile = await _db.ProviderProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
            throw new AppException("Provider profile not found.", 404);
        return profile;
    }

    public async Task<WorkingHourResponse> AddWorkingHourAsync(WorkingHourRequest request)
    {
        if (request.StartTime >= request.EndTime)
            throw new AppException("Start time must be before end time.");

        var profile = await GetMyProfileAsync();

        var overlaps = await _db.WorkingHours.AnyAsync(w =>
            w.ProviderId == profile.Id &&
            w.DayOfWeek == request.DayOfWeek &&
            w.StartTime < request.EndTime &&
            request.StartTime < w.EndTime);
        if (overlaps)
            throw new AppException("This period overlaps another working period on the same day.");

        var hour = new WorkingHour
        {
            Id = Guid.NewGuid(),
            ProviderId = profile.Id,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        _db.WorkingHours.Add(hour);
        await _db.SaveChangesAsync();
        return new WorkingHourResponse(hour.Id, hour.DayOfWeek, hour.StartTime, hour.EndTime);
    }

    public async Task<List<WorkingHourResponse>> GetWorkingHoursAsync()
    {
        var profile = await GetMyProfileAsync();
        return await _db.WorkingHours
            .Where(w => w.ProviderId == profile.Id)
            .OrderBy(w => w.DayOfWeek).ThenBy(w => w.StartTime)
            .Select(w => new WorkingHourResponse(w.Id, w.DayOfWeek, w.StartTime, w.EndTime))
            .ToListAsync();
    }

    public async Task DeleteWorkingHourAsync(Guid id)
    {
        var profile = await GetMyProfileAsync();
        var hour = await _db.WorkingHours.FirstOrDefaultAsync(w => w.Id == id && w.ProviderId == profile.Id);
        if (hour == null)
            throw new AppException("Working hour not found.", 404);

        _db.WorkingHours.Remove(hour);
        await _db.SaveChangesAsync();
    }

    public async Task<BlockedTimeResponse> AddBlockedTimeAsync(BlockedTimeRequest request)
    {
        if (request.StartUtc.Kind != DateTimeKind.Utc || request.EndUtc.Kind != DateTimeKind.Utc)
            throw new AppException("Times must be in UTC, for example 2026-12-20T09:00:00Z.");
        if (request.StartUtc >= request.EndUtc)
            throw new AppException("Start must be before end.");

        var profile = await GetMyProfileAsync();

        var hasAppointment = await _db.Appointments.AnyAsync(a =>
            a.ProviderId == profile.Id &&
            (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed) &&
            a.StartUtc < request.EndUtc &&
            request.StartUtc < a.EndUtc);
        if (hasAppointment)
            throw new AppException("You have active appointments in this time. Cancel or reject them first.");

        var blocked = new BlockedTime
        {
            Id = Guid.NewGuid(),
            ProviderId = profile.Id,
            StartUtc = request.StartUtc,
            EndUtc = request.EndUtc,
            Reason = request.Reason
        };

        _db.BlockedTimes.Add(blocked);
        await _db.SaveChangesAsync();
        return new BlockedTimeResponse(blocked.Id, blocked.StartUtc, blocked.EndUtc, blocked.Reason);
    }

    public async Task<List<BlockedTimeResponse>> GetBlockedTimesAsync()
    {
        var profile = await GetMyProfileAsync();
        return await _db.BlockedTimes
            .Where(b => b.ProviderId == profile.Id)
            .OrderBy(b => b.StartUtc)
            .Select(b => new BlockedTimeResponse(b.Id, b.StartUtc, b.EndUtc, b.Reason))
            .ToListAsync();
    }

    public async Task DeleteBlockedTimeAsync(Guid id)
    {
        var profile = await GetMyProfileAsync();
        var blocked = await _db.BlockedTimes.FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == profile.Id);
        if (blocked == null)
            throw new AppException("Blocked time not found.", 404);

        _db.BlockedTimes.Remove(blocked);
        await _db.SaveChangesAsync();
    }
}