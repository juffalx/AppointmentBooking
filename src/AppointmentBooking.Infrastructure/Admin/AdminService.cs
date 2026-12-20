using AppointmentBooking.Application.Admin;
using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Services;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Identity;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Admin;

public class AdminService : IAdminService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;

    public AdminService(UserManager<ApplicationUser> userManager, AppDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    public async Task<PagedResult<AdminUserResponse>> GetUsersAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _userManager.Users.OrderBy(u => u.CreatedAt);
        var total = await query.CountAsync();
        var users = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        var items = new List<AdminUserResponse>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            items.Add(ToResponse(user, roles.FirstOrDefault() ?? ""));
        }

        return new PagedResult<AdminUserResponse>(items, page, pageSize, total);
    }

    public async Task<AdminUserResponse> DisableAsync(Guid id)
    {
        var user = await FindAsync(id);
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "";
        if (role == nameof(UserRole.Admin))
            throw new AppException("Admin accounts cannot be disabled.");

        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

        var tokens = await _db.RefreshTokens.Where(t => t.UserId == user.Id && t.RevokedAt == null).ToListAsync();
        foreach (var token in tokens)
            token.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ToResponse(user, role);
    }

    public async Task<AdminUserResponse> EnableAsync(Guid id)
    {
        var user = await FindAsync(id);
        await _userManager.SetLockoutEndDateAsync(user, null);

        var roles = await _userManager.GetRolesAsync(user);
        return ToResponse(user, roles.FirstOrDefault() ?? "");
    }

    private async Task<ApplicationUser> FindAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
            throw new AppException("User not found.", 404);
        return user;
    }

    private static AdminUserResponse ToResponse(ApplicationUser user, string role)
    {
        var disabled = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
        return new AdminUserResponse(user.Id, user.Email ?? "", user.FullName, role, disabled, user.CreatedAt);
    }
}
