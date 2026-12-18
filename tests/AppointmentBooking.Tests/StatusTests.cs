using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Appointments;
using AppointmentBooking.Infrastructure.Persistence;

namespace AppointmentBooking.Tests;

public class StatusTests
{
    private static (AppDbContext Db, Appointment Appointment, Guid ProviderUserId, Guid CustomerId) Setup(
        AppointmentStatus status = AppointmentStatus.Pending)
    {
        var providerUserId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var db = TestHelpers.NewDb();
        var (provider, svc) = TestHelpers.SeedProvider(db, providerUserId);
        var start = DateTime.UtcNow.AddDays(3);
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            ProviderId = provider.Id,
            ServiceId = svc.Id,
            StartUtc = start,
            EndUtc = start.AddMinutes(30),
            Status = status
        };
        db.Appointments.Add(appointment);
        db.SaveChanges();
        return (db, appointment, providerUserId, customerId);
    }

    private static AppointmentService ServiceFor(AppDbContext db, Guid userId)
    {
        return new AppointmentService(db, new FakeCurrentUser { UserId = userId });
    }

    [Fact]
    public async Task Provider_can_confirm_pending()
    {
        var (db, appointment, providerUserId, _) = Setup();

        var result = await ServiceFor(db, providerUserId).ConfirmAsync(appointment.Id);

        Assert.Equal("Confirmed", result.Status);
    }

    [Fact]
    public async Task Confirming_twice_gives_409()
    {
        var (db, appointment, providerUserId, _) = Setup();
        var service = ServiceFor(db, providerUserId);
        await service.ConfirmAsync(appointment.Id);

        var ex = await Assert.ThrowsAsync<AppException>(() => service.ConfirmAsync(appointment.Id));

        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Another_provider_gets_404()
    {
        var (db, appointment, _, _) = Setup();

        var ex = await Assert.ThrowsAsync<AppException>(
            () => ServiceFor(db, Guid.NewGuid()).ConfirmAsync(appointment.Id));

        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Customer_cannot_confirm()
    {
        var (db, appointment, _, customerId) = Setup();

        var ex = await Assert.ThrowsAsync<AppException>(
            () => ServiceFor(db, customerId).ConfirmAsync(appointment.Id));

        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Customer_can_cancel_own_appointment()
    {
        var (db, appointment, _, customerId) = Setup();

        var result = await ServiceFor(db, customerId).CancelAsync(appointment.Id);

        Assert.Equal("Cancelled", result.Status);
    }

    [Fact]
    public async Task Cancelled_appointment_cannot_be_confirmed()
    {
        var (db, appointment, providerUserId, _) = Setup(AppointmentStatus.Cancelled);

        var ex = await Assert.ThrowsAsync<AppException>(
            () => ServiceFor(db, providerUserId).ConfirmAsync(appointment.Id));

        Assert.Equal(409, ex.StatusCode);
    }
}