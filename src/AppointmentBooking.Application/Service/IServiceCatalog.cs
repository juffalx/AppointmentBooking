namespace AppointmentBooking.Application.Services;

public interface IServiceCatalog
{
    Task<ServiceResponse> CreateAsync(CreateServiceRequest request);
    Task<List<ServiceResponse>> GetMineAsync();
    Task<ServiceResponse> UpdateAsync(Guid id, UpdateServiceRequest request);
    Task DeleteAsync(Guid id);
    Task<PagedResult<ServiceResponse>> GetPublicAsync(int? categoryId, int page, int pageSize);
    Task<ServiceResponse> GetByIdAsync(Guid id);
}
