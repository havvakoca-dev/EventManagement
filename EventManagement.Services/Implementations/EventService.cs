using EventManagement.Data.Entities;
using EventManagement.Data.Repositories.Interfaces;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Mapping;
using EventManagement.Services.Results;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;
using EventManagement.Shared.Enums;

namespace EventManagement.Services.Implementations;

public class EventService(IUnitOfWork unitOfWork) : IEventService
{
    // ---------- Read methods ----------

    public async Task<PagedResult<EventDto>> GetFilteredEventsAsync(EventFilter filter)
    {
        var page = await unitOfWork.Events.GetFilteredEventsAsync(
            filter.CategoryId, filter.City, filter.FromDate, filter.ToDate,
            filter.PageNumber, filter.PageSize);

        return page.ToDto();
    }

    public async Task<EventDto?> GetPublishedEventAsync(int eventId, string? currentUserId)
    {
        var eventItem = await unitOfWork.Events.GetEventWithDetailsAsync(eventId);

        // Drafts are never public. Cancelled events stay reachable by link so the page can explain why.
        if (eventItem is not { Status: EventStatus.Published or EventStatus.Cancelled })
            return null;

        var dto = eventItem.ToDto();
        dto.ConfirmedCount = await unitOfWork.Registrations.GetConfirmedCountAsync(eventId);

        // Anonymous visitors have no registration to look up.
        if (currentUserId is not null)
        {
            var registration = await unitOfWork.Registrations.GetByEventAndUserAsync(eventId, currentUserId);

            // A cancelled row still exists in the table, so it counts as "not registered".
            if (registration is not null && registration.Status != RegistrationStatus.Cancelled)
                dto.MyRegistrationStatus = registration.Status;
        }

        return dto;
    }

    public async Task<PagedResult<EventDto>> GetMyOrganizedEventsAsync(string organizerId, int pageNumber, int pageSize)
    {
        var page = await unitOfWork.Events.GetByOrganizerIdAsync(organizerId, pageNumber, pageSize);
        return page.ToDto();
    }

    public async Task<PagedResult<EventDto>> GetAllEventsForAdminAsync(int pageNumber, int pageSize)
    {
        var page = await unitOfWork.Events.GetAllEventsWithDetailsAsync(pageNumber, pageSize);
        return page.ToDto();
    }
    // ---------- Write methods ----------

    public async Task<EventDto> CreateEventAsync(EventUpsertDto dto, string organizerId)
    {
        var eventItem = new Event
        {
            OrganizerId = organizerId,
            Status = EventStatus.Draft
        };
        ApplyValues(eventItem, dto, await ResolveVenueAsync(dto));

        await unitOfWork.Events.AddAsync(eventItem);

        // One SaveChanges: a new venue and the event are saved together (all or nothing).
        await unitOfWork.SaveChangesAsync();

        // Reload with details so the DTO also has the category name.
        var created = await unitOfWork.Events.GetEventWithDetailsAsync(eventItem.Id);
        return created!.ToDto();
    }
    public async Task<EventOperationResult> UpdateEventAsync(
        int eventId, EventUpsertDto dto, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return result;

        // Only a Draft can be edited. Published events are fixed for registered users.
        if (eventItem.Status != EventStatus.Draft)
            return EventOperationResult.InvalidState;

        ApplyValues(eventItem, dto, await ResolveVenueAsync(dto));
        await unitOfWork.SaveChangesAsync();

        return EventOperationResult.Success;
    }

    public async Task<EventOperationResult> ExtendEndDateAsync(
        int eventId, DateTime newEndDate, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return result;

        var now = DateTime.UtcNow;

        if (eventItem.Status != EventStatus.Published)
            return EventOperationResult.InvalidState;

        if (eventItem.EndDate <= now)
            return EventOperationResult.InvalidState;

        if (newEndDate <= now)
            return EventOperationResult.InvalidEndDate;

        if (newEndDate <= eventItem.EndDate)
            return EventOperationResult.InvalidEndDate;

        eventItem.EndDate = newEndDate;
        await unitOfWork.SaveChangesAsync();

        return EventOperationResult.Success;
    }

    public async Task<(EventOperationResult Result, EventUpsertDto? Event)> GetEditableEventAsync(
        int eventId, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return (result, null);

        // Only a Draft can be edited. Published events are fixed for registered users.
        if (eventItem.Status != EventStatus.Draft)
            return (EventOperationResult.InvalidState, null);

        return (result, eventItem.ToUpsertDto());
    }

    public async Task<EventOperationResult> PublishEventAsync(int eventId, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return result;

        // Only a Draft can be published.
        if (eventItem.Status != EventStatus.Draft)
            return EventOperationResult.InvalidState;

        eventItem.Status = EventStatus.Published;
        await unitOfWork.SaveChangesAsync();

        return EventOperationResult.Success;
    }

    public async Task<EventOperationResult> CancelEventAsync(int eventId, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return result;

        // Only a Published event can be cancelled.
        if (eventItem.Status != EventStatus.Published)
            return EventOperationResult.InvalidState;

        eventItem.Status = EventStatus.Cancelled;
        await unitOfWork.SaveChangesAsync();

        return EventOperationResult.Success;
    }

    public async Task<EventOperationResult> DeleteEventAsync(int eventId, string currentUserId, bool isAdmin)
    {
        var (result, eventItem) = await LoadManageableEventAsync(eventId, currentUserId, isAdmin);
        if (eventItem is null)
            return result;

        // Only a Draft can be deleted (it has no registrations yet).
        if (eventItem.Status != EventStatus.Draft)
            return EventOperationResult.InvalidState;

        unitOfWork.Events.Delete(eventItem);
        await unitOfWork.SaveChangesAsync();

        return EventOperationResult.Success;
    }

    // ---------- Helpers ----------

    // Loads the event and checks the ownership rule in ONE place:
    // NotFound if missing, Forbidden if the user is neither the owner nor an admin.
    private async Task<(EventOperationResult Result, Event? EventItem)> LoadManageableEventAsync(
        int eventId, string currentUserId, bool isAdmin)
    {
        var eventItem = await unitOfWork.Events.GetEventWithDetailsAsync(eventId);
        if (eventItem is null)
            return (EventOperationResult.NotFound, null);

        if (!isAdmin && eventItem.OrganizerId != currentUserId)
            return (EventOperationResult.Forbidden, null);

        return (EventOperationResult.Success, eventItem);
    }

    // Copies the form values onto the entity. Used by both Create and Update.
    private static void ApplyValues(Event eventItem, EventUpsertDto dto, Venue venue)
    {
        eventItem.Title = dto.Title;
        eventItem.Description = dto.Description;
        eventItem.StartDate = dto.StartDate;
        eventItem.EndDate = dto.EndDate;
        eventItem.Capacity = dto.Capacity;
        eventItem.CategoryId = dto.CategoryId;
        eventItem.Venue = venue;
    }

    // Returns the existing venue, or a NEW venue that is not saved yet.
    // Saving happens once, in the calling method.
    private async Task<Venue> ResolveVenueAsync(EventUpsertDto dto)
    {
        var matches = await unitOfWork.Venues.FindAsync(v =>
            v.Name == dto.VenueName &&
            v.Street == dto.VenueStreet &&
            v.City == dto.VenueCity &&
            v.PostalCode == dto.VenuePostalCode);

        return matches.FirstOrDefault() ?? new Venue
        {
            Name = dto.VenueName,
            Street = dto.VenueStreet,
            City = dto.VenueCity,
            PostalCode = dto.VenuePostalCode
        };
    }
}