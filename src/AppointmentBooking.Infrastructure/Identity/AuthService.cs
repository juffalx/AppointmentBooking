using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AppointmentBooking.Application.Auth;
using AppointmentBooking.Application.Common;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Domain.Enums;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AppointmentBooking.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;
    private readonly JwtSettings _jwt;

    public AuthService(UserManager<ApplicationUser> userManager, AppDbContext db, IOptions<JwtSettings> jwt)
    {
        _userManager = userManager;
        _db = db;
        _jwt = jwt.Value;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        if (request.Role != UserRole.Provider && request.Role != UserRole.Customer)
            throw new AppException("Role must be Provider or Customer.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new AppException(string.Join(" ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, request.Role.ToString());

        if (request.Role == UserRole.Provider)
        {
            _db.ProviderProfiles.Add(new ProviderProfile
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                BusinessName = request.FullName,
                TimeZone = "Africa/Addis_Ababa"
            });
            await _db.SaveChangesAsync();
        }

        return new RegisterResponse(user.Id, user.Email!, request.Role.ToString());
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            throw new AppException("Email or password is wrong.", 401);

        if (await _userManager.IsLockedOutAsync(user))
            throw new AppException("This account is disabled.", 403);

        var roles = await _userManager.GetRolesAsync(user);
        return await IssueTokensAsync(user, roles.First());
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        if (stored == null)
            throw new AppException("Invalid refresh token.", 401);

        if (stored.RevokedAt != null)
        {
            var active = await _db.RefreshTokens
                .Where(t => t.UserId == stored.UserId && t.RevokedAt == null)
                .ToListAsync();
            foreach (var token in active)
                token.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            throw new AppException("Invalid refresh token.", 401);
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
            throw new AppException("Refresh token expired. Please log in again.", 401);

        var user = await _userManager.FindByIdAsync(stored.UserId.ToString());

        if (user != null && await _userManager.IsLockedOutAsync(user))
            throw new AppException("This account is disabled.", 403);
        if (user == null)
            throw new AppException("Invalid refresh token.", 401);

        stored.RevokedAt = DateTime.UtcNow;
        var roles = await _userManager.GetRolesAsync(user);
        return await IssueTokensAsync(user, roles.First());
    }

    public async Task LogoutAsync(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null);
        if (stored != null)
        {
            stored.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    private async Task<AuthResponse> IssueTokensAsync(ApplicationUser user, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        var jwtToken = new JwtSecurityToken(
            _jwt.Issuer, _jwt.Audience, claims,
            expires: expires, signingCredentials: credentials);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = Hash(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshExpiryDays)
        });
        await _db.SaveChangesAsync();

        return new AuthResponse(accessToken, expires, role, refreshToken);
    }

    private static string Hash(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
