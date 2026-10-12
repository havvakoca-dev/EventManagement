using EventManagement.Data.Entities;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Mapping;

public static class EventMappingExtensions
{
    // Entity -> output DTO. Organizer may be null when it was not loaded.
    public static EventDto ToDto(this Event e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        Description = e.Description,
        StartDate = e.StartDate,
        EndDate = e.EndDate,
        Capacity = e.Capacity,
        Status = e.Status,
        CategoryId = e.CategoryId,
        CategoryName = e.Category?.Name ?? string.Empty,
        VenueName = e.Venue?.Name ?? string.Empty,
        VenueStreet = e.Venue?.Street ?? string.Empty,
        VenueCity = e.Venue?.City ?? string.Empty,
        VenuePostalCode = e.Venue?.PostalCode,
        OrganizerId = e.OrganizerId,
        OrganizerName = e.Organizer?.FullName
    };

    // Entity -> input DTO, used to fill the edit form.
    public static EventUpsertDto ToUpsertDto(this Event e) => new()
    {
        Title = e.Title,
        Description = e.Description,
        StartDate = e.StartDate,
        EndDate = e.EndDate,
        Capacity = e.Capacity,
        CategoryId = e.CategoryId,
        VenueName = e.Venue?.Name ?? string.Empty,
        VenueStreet = e.Venue?.Street ?? string.Empty,
        VenueCity = e.Venue?.City ?? string.Empty,
        VenuePostalCode = e.Venue?.PostalCode
    };

    // Maps a page of entities to a page of DTOs, keeping the paging info.
    public static PagedResult<EventDto> ToDto(this PagedResult<Event> page) => new()
    {
        Items = page.Items.Select(e => e.ToDto()).ToList(),
        PageNumber = page.PageNumber,
        PageSize = page.PageSize,
        TotalCount = page.TotalCount
    };
}