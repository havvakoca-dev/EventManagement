using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync();
    Task<bool> ExistsAsync(int categoryId);
}