namespace AppointmentBooking.Application.Appointments;

public interface IAppointmentService
{
    Task<List<SlotResponse>> GetSlotsAsync(Guid serviceId, DateOnly date);
    Task<AppointmentResponse> BookAsync(BookAppointmentRequest request);
    Task<List<AppointmentResponse>> GetMineAsync();
    Task<AppointmentResponse> ConfirmAsync(Guid id);
    Task<AppointmentResponse> RejectAsync(Guid id);
    Task<AppointmentResponse> CancelAsync(Guid id);
    Task<AppointmentResponse> CompleteAsync(Guid id);
}
