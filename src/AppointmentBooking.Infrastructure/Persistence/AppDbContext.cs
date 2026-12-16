using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>{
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
}


// Your AppDbContext class is the bridge between your C# domain entities and 
// your PostgreSQL database via EF Core:

// Inherits from DbContext: Gives you EF Core's change tracking, 
// LINQ-to-SQL translation, and 
// database session management

// DbSet  የሚለው Each property represents a database table mapped to an entity ስለዚ 
// database ላይ ተመሳሳይ ከላይ ያሉትን ቴብሎችን እናገኛቸዋለ፤ doc ፎልደር ውስጥ ሙሉ ዳታቤዝ ፎቶ አለ 