namespace AppointmentBooking.Application.Availability;

public interface IAvailabilityService
{
    Task<WorkingHourResponse> AddWorkingHourAsync(WorkingHourRequest request);
    Task<List<WorkingHourResponse>> GetWorkingHoursAsync();
    Task DeleteWorkingHourAsync(Guid id);
    Task<BlockedTimeResponse> AddBlockedTimeAsync(BlockedTimeRequest request);
    Task<List<BlockedTimeResponse>> GetBlockedTimesAsync();
    Task DeleteBlockedTimeAsync(Guid id);
}