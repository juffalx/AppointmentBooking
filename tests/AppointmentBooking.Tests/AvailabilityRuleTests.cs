using AppointmentBooking.Application.Availability;
using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Availability;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Tests;

public class AvailabilityRuleTests
{
    private static (AvailabilityService Availability, AppDbContext Db, ProviderProfile Provider, Service Svc) Create()
    {
        var userId = Guid.NewGuid();
        var db = TestHelpers.NewDb();
        var (provider, svc) = TestHelpers.SeedProvider(db, userId);
        var availability = new AvailabilityService(db, new FakeCurrentUser { UserId = userId });
        return (availability, db, provider, svc);
    }

    [Fact]
    public async Task Start_after_end_is_rejected()
    {
        var (availability, _, _, _) = Create();
        var request = new WorkingHourRequest(DayOfWeek.Monday, new TimeOnly(17, 0), new TimeOnly(9, 0));

        var ex = await Assert.ThrowsAsync<AppException>(() => availability.AddWorkingHourAsync(request));

        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Overlapping_period_is_rejected()
    {
        var (availability, _, _, _) = Create();
        await availability.AddWorkingHourAsync(new WorkingHourRequest(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));

        var overlap = new WorkingHourRequest(DayOfWeek.Monday, new TimeOnly(11, 0), new TimeOnly(13, 0));

        await Assert.ThrowsAsync<AppException>(() => availability.AddWorkingHourAsync(overlap));
    }

    [Fact]
    public async Task Periods_that_only_touch_are_allowed()
    {
        var (availability, db, _, _) = Create();
        await availability.AddWorkingHourAsync(new WorkingHourRequest(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));

        await availability.AddWorkingHourAsync(new WorkingHourRequest(DayOfWeek.Monday, new TimeOnly(12, 0), new TimeOnly(14, 0)));

        Assert.Equal(2, await db.WorkingHours.CountAsync());
    }

    [Fact]
    public async Task Blocking_time_with_active_appointment_is_rejected()
    {
        var (availability, db, provider, svc) = Create();
        var start = DateTime.UtcNow.Date.AddDays(10).AddHours(6);
        db.Appointments.Add(new Appointment
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            ProviderId = provider.Id,
            ServiceId = svc.Id,
            StartUtc = start,
            EndUtc = start.AddMinutes(30),
            Status = AppointmentStatus.Pending
        });
        db.SaveChanges();

        var request = new BlockedTimeRequest(start.AddHours(-1), start.AddHours(1), null);

        await Assert.ThrowsAsync<AppException>(() => availability.AddBlockedTimeAsync(request));
    }
}