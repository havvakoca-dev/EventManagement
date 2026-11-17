using EventManagement.Data.Entities;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Mapping;

public static class RegistrationMappingExtensions
{
    // Needs Event, Event.Category and Event.Venue to be loaded (GetByUserIdAsync does that).
    public static RegistrationDto ToDto(this Registration r) => new()
    {
        Id = r.Id,
        Status = r.Status,
        RegisteredAt = r.RegisteredAt,
        EventId = r.EventId,
        EventTitle = r.Event?.Title ?? string.Empty,
        EventStartDate = r.Event?.StartDate ?? default,
        EventEndDate = r.Event?.EndDate ?? default,
        EventStatus = r.Event?.Status ?? default,
        CategoryName = r.Event?.Category?.Name ?? string.Empty,
        VenueName = r.Event?.Venue?.Name ?? string.Empty,
        VenueCity = r.Event?.Venue?.City ?? string.Empty
    };

    public static PagedResult<RegistrationDto> ToDto(this PagedResult<Registration> page) => new()
    {
        Items = page.Items.Select(r => r.ToDto()).ToList(),
        PageNumber = page.PageNumber,
        PageSize = page.PageSize,
        TotalCount = page.TotalCount
    };
}