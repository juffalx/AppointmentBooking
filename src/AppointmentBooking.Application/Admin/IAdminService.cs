using AppointmentBooking.Application.Services;

namespace AppointmentBooking.Application.Admin;

public interface IAdminService
{
    Task<PagedResult<AdminUserResponse>> GetUsersAsync(int page, int pageSize);
    Task<AdminUserResponse> DisableAsync(Guid id);
    Task<AdminUserResponse> EnableAsync(Guid id);
}
