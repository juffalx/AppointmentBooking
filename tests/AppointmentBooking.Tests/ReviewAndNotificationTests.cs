using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Reviews;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Appointments;
using AppointmentBooking.Infrastructure.Persistence;
using AppointmentBooking.Infrastructure.Reviews;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Tests;

public class ReviewAndNotificationTests
{
    private static (AppDbContext Db, Appointment Appointment, Guid ProviderUserId, Guid CustomerId) Setup(
        AppointmentStatus status, DateTime start)
    {
        var providerUserId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var db = TestHelpers.NewDb();
        var (provider, svc) = TestHelpers.SeedProvider(db, providerUserId);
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

    private static AppointmentService AppointmentsFor(AppDbContext db, Guid userId)
    {
        return new AppointmentService(db, new FakeCurrentUser { UserId = userId });
    }

    private static ReviewService ReviewsFor(AppDbContext db, Guid userId)
    {
        return new ReviewService(db, new FakeCurrentUser { UserId = userId });
    }

    private static CreateReviewRequest GoodReview()
    {
        return new CreateReviewRequest { Rating = 5, Comment = "Great" };
    }

    [Fact]
    public async Task Complete_before_the_end_gives_409()
    {
        var (db, appointment, providerUserId, _) = Setup(AppointmentStatus.Confirmed, DateTime.UtcNow.AddDays(1));

        var ex = await Assert.ThrowsAsync<AppException>(
            () => AppointmentsFor(db, providerUserId).CompleteAsync(appointment.Id));

        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Complete_after_the_end_works_and_notifies_the_customer()
    {
        var (db, appointment, providerUserId, customerId) = Setup(AppointmentStatus.Confirmed, DateTime.UtcNow.AddHours(-2));

        var result = await AppointmentsFor(db, providerUserId).CompleteAsync(appointment.Id);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(1, await db.Notifications.CountAsync(n => n.UserId == customerId));
    }

    [Fact]
    public async Task Confirm_notifies_the_customer()
    {
        var (db, appointment, providerUserId, customerId) = Setup(AppointmentStatus.Pending, DateTime.UtcNow.AddDays(2));

        await AppointmentsFor(db, providerUserId).ConfirmAsync(appointment.Id);

        Assert.Equal(1, await db.Notifications.CountAsync(n => n.UserId == customerId));
    }

    [Fact]
    public async Task Cancel_by_customer_notifies_the_provider()
    {
        var (db, appointment, providerUserId, customerId) = Setup(AppointmentStatus.Pending, DateTime.UtcNow.AddDays(2));

        await AppointmentsFor(db, customerId).CancelAsync(appointment.Id);

        Assert.Equal(1, await db.Notifications.CountAsync(n => n.UserId == providerUserId));
    }

    [Fact]
    public async Task Review_needs_a_completed_appointment()
    {
        var (db, appointment, _, customerId) = Setup(AppointmentStatus.Confirmed, DateTime.UtcNow.AddHours(-2));

        var ex = await Assert.ThrowsAsync<AppException>(
            () => ReviewsFor(db, customerId).CreateAsync(appointment.Id, GoodReview()));

        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Customer_can_review_once()
    {
        var (db, appointment, _, customerId) = Setup(AppointmentStatus.Completed, DateTime.UtcNow.AddHours(-2));
        var reviews = ReviewsFor(db, customerId);

        var first = await reviews.CreateAsync(appointment.Id, GoodReview());
        var ex = await Assert.ThrowsAsync<AppException>(() => reviews.CreateAsync(appointment.Id, GoodReview()));

        Assert.Equal(5, first.Rating);
        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Another_customer_cannot_review()
    {
        var (db, appointment, _, _) = Setup(AppointmentStatus.Completed, DateTime.UtcNow.AddHours(-2));

        var ex = await Assert.ThrowsAsync<AppException>(
            () => ReviewsFor(db, Guid.NewGuid()).CreateAsync(appointment.Id, GoodReview()));

        Assert.Equal(404, ex.StatusCode);
    }
}
