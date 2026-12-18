namespace AppointmentBooking.Application.Providers;

public interface IProviderService
{
    Task<ProviderProfileResponse> GetMineAsync();
    Task<ProviderProfileResponse> UpdateMineAsync(UpdateProviderProfileRequest request);
    Task<ProviderProfileResponse> GetByIdAsync(Guid id);
}
