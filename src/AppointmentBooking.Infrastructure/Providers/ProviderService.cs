using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Providers;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Providers;

public class ProviderService : IProviderService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ProviderService(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<ProviderProfileResponse> GetMineAsync()
    {
        return ToResponse(await GetMyProfileAsync());
    }

    public async Task<ProviderProfileResponse> UpdateMineAsync(UpdateProviderProfileRequest request)
    {
        if (!TimeZoneInfo.TryFindSystemTimeZoneById(request.TimeZone, out _))
            throw new AppException("Time zone is not valid, for example Africa/Addis_Ababa.");

        var profile = await GetMyProfileAsync();
        profile.BusinessName = request.BusinessName;
        profile.Bio = request.Bio;
        profile.TimeZone = request.TimeZone;
        await _db.SaveChangesAsync();
        return ToResponse(profile);
    }

    public async Task<ProviderProfileResponse> GetByIdAsync(Guid id)
    {
        var profile = await _db.ProviderProfiles.FirstOrDefaultAsync(p => p.Id == id);
        if (profile == null)
            throw new AppException("Provider not found.", 404);
        return ToResponse(profile);
    }

    private async Task<ProviderProfile> GetMyProfileAsync()
    {
        var userId = _currentUser.UserId;
        var profile = await _db.ProviderProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
            throw new AppException("Provider profile not found.", 404);
        return profile;
    }

    private static ProviderProfileResponse ToResponse(ProviderProfile p)
    {
        return new ProviderProfileResponse(p.Id, p.BusinessName, p.Bio, p.TimeZone);
    }
}
