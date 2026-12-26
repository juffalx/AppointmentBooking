using AppointmentBooking.Application.Common;
using AppointmentBooking.Application.Services;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Services;

public class ServiceCatalog : IServiceCatalog
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ServiceCatalog(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private async Task<ProviderProfile> GetMyProfileAsync()
    {
        var userId = _currentUser.UserId;
        var profile = await _db.ProviderProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
            throw new AppException("Provider profile not found.", 404);
        return profile;
    }

    public async Task<ServiceResponse> CreateAsync(CreateServiceRequest request)
    {
        var profile = await GetMyProfileAsync();
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category == null)
            throw new AppException("Category does not exist.");

        var service = new Service
        {
            Id = Guid.NewGuid(),
            ProviderId = profile.Id,
            CategoryId = category.Id,
            Name = request.Name,
            DurationMinutes = request.DurationMinutes,
            Price = request.Price
        };

        _db.Services.Add(service);
        await _db.SaveChangesAsync();
        return ToResponse(service, profile.BusinessName, category.Name);
    }

    public async Task<List<ServiceResponse>> GetMineAsync()
    {
        var profile = await GetMyProfileAsync();
        return await _db.Services
            .Where(s => s.ProviderId == profile.Id)
            .OrderBy(s => s.Name)
            .Select(s => new ServiceResponse(s.Id, s.ProviderId, profile.BusinessName,
                s.CategoryId, s.Category!.Name, s.Name, s.DurationMinutes, s.Price, s.IsActive))
            .ToListAsync();
    }

    public async Task<ServiceResponse> UpdateAsync(Guid id, UpdateServiceRequest request)
    {
        var profile = await GetMyProfileAsync();
        var service = await _db.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == profile.Id);
        if (service == null)
            throw new AppException("Service not found.", 404);

        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category == null)
            throw new AppException("Category does not exist.");

        service.CategoryId = category.Id;
        service.Name = request.Name;
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        service.IsActive = request.IsActive;

        await _db.SaveChangesAsync();
        return ToResponse(service, profile.BusinessName, category.Name);
    }

    public async Task DeleteAsync(Guid id)
    {
        var profile = await GetMyProfileAsync();
        var service = await _db.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == profile.Id);
        if (service == null)
            throw new AppException("Service not found.", 404);

        var hasAppointments = await _db.Appointments.AnyAsync(a => a.ServiceId == id);
        if (hasAppointments)
            throw new AppException("This service has appointments. Set IsActive to false instead.");

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResult<ServiceResponse>> GetPublicAsync(int? categoryId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _db.Services.Where(s => s.IsActive);
        if (categoryId.HasValue)
            query = query.Where(s => s.CategoryId == categoryId.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(s => s.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ServiceResponse(s.Id, s.ProviderId, s.Provider!.BusinessName,
                s.CategoryId, s.Category!.Name, s.Name, s.DurationMinutes, s.Price, s.IsActive))
            .ToListAsync();

        return new PagedResult<ServiceResponse>(items, page, pageSize, total);
    }

    private static ServiceResponse ToResponse(Service s, string providerName, string categoryName)
    {
        return new ServiceResponse(s.Id, s.ProviderId, providerName,
            s.CategoryId, categoryName, s.Name, s.DurationMinutes, s.Price, s.IsActive);
    }

    public async Task<ServiceResponse> GetByIdAsync(Guid id)
    {
        var service = await _db.Services
            .Where(s => s.Id == id && s.IsActive)
            .Select(s => new ServiceResponse(s.Id, s.ProviderId, s.Provider!.BusinessName,
                s.CategoryId, s.Category!.Name, s.Name, s.DurationMinutes, s.Price, s.IsActive))
            .FirstOrDefaultAsync();

        if (service == null)
            throw new AppException("Service not found.", 404);

        return service;
    }
}