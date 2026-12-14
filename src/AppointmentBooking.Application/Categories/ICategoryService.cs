namespace AppointmentBooking.Application.Categories;

public record CategoryResponse(int Id, string Name);

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();
}