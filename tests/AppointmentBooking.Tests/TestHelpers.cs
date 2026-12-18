using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Tests;

public class FakeCurrentUser : ICurrentUser
{
    public Guid UserId { get; set; }
}

public static class TestHelpers
{
    public static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static DateOnly NextMonday()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        while (date.DayOfWeek != DayOfWeek.Monday)
            date = date.AddDays(1);
        return date;
    }

    public static DateTime UtcAt(DateOnly date, int hour, int minute = 0)
    {
        return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0, DateTimeKind.Utc);
    }

    public static (ProviderProfile Provider, Service Svc) SeedProvider(AppDbContext db, Guid userId)
    {
        var provider = new ProviderProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            BusinessName = "Test Barber",
            TimeZone = "Africa/Addis_Ababa"
        };
        var svc = new Service
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            Category = new Category { Name = "Barber" },
            Name = "Haircut",
            DurationMinutes = 30,
            Price = 150
        };
        db.Services.Add(svc);
        db.SaveChanges();
        return (provider, svc);
    }

    public static void AddWorkingHour(AppDbContext db, Guid providerId, DayOfWeek day, int startHour, int endHour)
    {
        db.WorkingHours.Add(new WorkingHour
        {
            Id = Guid.NewGuid(),
            ProviderId = providerId,
            DayOfWeek = day,
            StartTime = new TimeOnly(startHour, 0),
            EndTime = new TimeOnly(endHour, 0)
        });
        db.SaveChanges();
    }
}