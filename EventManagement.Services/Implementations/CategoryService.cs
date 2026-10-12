using EventManagement.Data.Repositories.Interfaces;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Mapping;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Implementations;

public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
    {
        var categories = await unitOfWork.Categories.GetAllAsync();

        return categories
            .OrderBy(c => c.Name)
            .Select(c => c.ToDto())
            .ToList();
    }

    public async Task<bool> ExistsAsync(int categoryId)
        => await unitOfWork.Categories.GetByIdAsync(categoryId) is not null;
}