using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Appointments;
using AppointmentBooking.Infrastructure.Persistence;

namespace AppointmentBooking.Tests;

public class SlotTests
{
    private static (AppointmentService Appointments, AppDbContext Db, ProviderProfile Provider, Service Svc) Create()
    {
        var db = TestHelpers.NewDb();
        var (provider, svc) = TestHelpers.SeedProvider(db, Guid.NewGuid());
        TestHelpers.AddWorkingHour(db, provider.Id, DayOfWeek.Monday, 9, 12);
        TestHelpers.AddWorkingHour(db, provider.Id, DayOfWeek.Monday, 14, 17);
        var appointments = new AppointmentService(db, new FakeCurrentUser { UserId = Guid.NewGuid() });
        return (appointments, db, provider, svc);
    }

    private static async Task<List<string>> LocalStartsAsync(AppointmentService appointments, Service svc, DateOnly date)
    {
        var slots = await appointments.GetSlotsAsync(svc.Id, date);
        return slots.Select(s => s.LocalStart).ToList();
    }

    [Fact]
    public async Task Lunch_gap_has_no_slots()
    {
        var (appointments, _, _, svc) = Create();

        var starts = await LocalStartsAsync(appointments, svc, TestHelpers.NextMonday());

        Assert.Equal(12, starts.Count);
        Assert.Contains("09:00", starts);
        Assert.DoesNotContain("12:00", starts);
        Assert.DoesNotContain("13:30", starts);
        Assert.Contains("14:00", starts);
        Assert.Contains("16:30", starts);
    }

    [Fact]
    public async Task Day_without_working_hours_has_no_slots()
    {
        var (appointments, _, _, svc) = Create();
        var sunday = TestHelpers.NextMonday().AddDays(-1);

        var starts = await LocalStartsAsync(appointments, svc, sunday);

        Assert.Empty(starts);
    }

    [Fact]
    public async Task Pending_appointment_removes_its_slot()
    {
        var (appointments, db, provider, svc) = Create();
        var date = TestHelpers.NextMonday();
        var start = TestHelpers.UtcAt(date, 6);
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

        var starts = await LocalStartsAsync(appointments, svc, date);

        Assert.DoesNotContain("09:00", starts);
        Assert.Contains("09:30", starts);
    }

    [Fact]
    public async Task Cancelled_appointment_frees_its_slot()
    {
        var (appointments, db, provider, svc) = Create();
        var date = TestHelpers.NextMonday();
        var start = TestHelpers.UtcAt(date, 6);
        db.Appointments.Add(new Appointment
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            ProviderId = provider.Id,
            ServiceId = svc.Id,
            StartUtc = start,
            EndUtc = start.AddMinutes(30),
            Status = AppointmentStatus.Cancelled
        });
        db.SaveChanges();

        var starts = await LocalStartsAsync(appointments, svc, date);

        Assert.Contains("09:00", starts);
    }

    [Fact]
    public async Task Blocked_time_removes_slots()
    {
        var (appointments, db, provider, svc) = Create();
        var date = TestHelpers.NextMonday();
        db.BlockedTimes.Add(new BlockedTime
        {
            Id = Guid.NewGuid(),
            ProviderId = provider.Id,
            StartUtc = TestHelpers.UtcAt(date, 6),
            EndUtc = TestHelpers.UtcAt(date, 7)
        });
        db.SaveChanges();

        var starts = await LocalStartsAsync(appointments, svc, date);

        Assert.DoesNotContain("09:00", starts);
        Assert.DoesNotContain("09:30", starts);
        Assert.Contains("10:00", starts);
    }
}