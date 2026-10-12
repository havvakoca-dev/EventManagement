using EventManagement.Data.Entities;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Mapping;

public static class OrganizerRequestMappingExtensions
{
    // Needs the User to be loaded (GetPendingRequestsWithUserAsync does that).
    public static OrganizerRequestDto ToDto(this OrganizerRequest r) => new()
    {
        Id = r.Id,
        UserId = r.UserId,
        UserFullName = r.User?.FullName ?? string.Empty,
        UserEmail = r.User?.Email,
        RequestedAt = r.RequestedAt,
        Status = r.Status
    };
}