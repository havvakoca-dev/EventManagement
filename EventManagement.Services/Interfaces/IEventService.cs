using EventManagement.Services.Results;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

public interface IEventService
{
    // Public: only Published events.
    Task<PagedResult<EventDto>> GetFilteredEventsAsync(EventFilter filter);
    Task<EventDto?> GetPublishedEventAsync(int eventId, string? currentUserId);

    // Organizer / admin.
    Task<EventDto> CreateEventAsync(EventUpsertDto dto, string organizerId);
    Task<EventOperationResult> UpdateEventAsync(int eventId, EventUpsertDto dto, string currentUserId, bool isAdmin);
    Task<(EventOperationResult Result, EventUpsertDto? Event)> GetEditableEventAsync(int eventId, string currentUserId, bool isAdmin);

    Task<EventOperationResult> PublishEventAsync(int eventId, string currentUserId, bool isAdmin);
    Task<EventOperationResult> CancelEventAsync(int eventId, string currentUserId, bool isAdmin);
    Task<EventOperationResult> DeleteEventAsync(int eventId, string currentUserId, bool isAdmin);

    Task<PagedResult<EventDto>> GetMyOrganizedEventsAsync(string organizerId, int pageNumber, int pageSize);
    Task<PagedResult<EventDto>> GetAllEventsForAdminAsync(int pageNumber, int pageSize);
    Task<EventOperationResult> ExtendEndDateAsync(int eventId, DateTime newEndDate, string currentUserId, bool isAdmin);
}