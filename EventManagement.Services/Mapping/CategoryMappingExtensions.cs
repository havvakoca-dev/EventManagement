using EventManagement.Data.Entities;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Mapping;

public static class CategoryMappingExtensions
{
    public static CategoryDto ToDto(this Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description
    };
}