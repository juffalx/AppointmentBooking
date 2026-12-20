using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProviderProfile> ProviderProfiles => Set<ProviderProfile>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<WorkingHour> WorkingHours => Set<WorkingHour>();
    public DbSet<BlockedTime> BlockedTimes => Set<BlockedTime>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<ProviderProfile>(e =>
        {
            e.Property(x => x.BusinessName).HasMaxLength(150);
            e.Property(x => x.Bio).HasMaxLength(1000);
            e.Property(x => x.TimeZone).HasMaxLength(100);
            e.HasOne<ApplicationUser>().WithOne().HasForeignKey<ProviderProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Service>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150);
            e.Property(x => x.Price).HasPrecision(10, 2);
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BlockedTime>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(250);
        });

        builder.Entity<Appointment>(e =>
        {
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasIndex(x => new { x.ProviderId, x.StartUtc, x.EndUtc });
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Provider).WithMany().HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RefreshToken>(e =>
        {
            e.Property(x => x.TokenHash).HasMaxLength(128);
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId);
        });

        builder.Entity<Review>(e =>
        {
            e.Property(x => x.Comment).HasMaxLength(1000);
            e.HasOne<Appointment>().WithOne().HasForeignKey<Review>(x => x.AppointmentId);
        });

        builder.Entity<Notification>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.Message).HasMaxLength(1000);
            e.HasIndex(x => new { x.UserId, x.IsRead });
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId);
        });
    }
}
