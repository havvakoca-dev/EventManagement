using EventManagement.Data.Entities;
using EventManagement.Services.Results;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

public interface IOrganizerRequestService
{
    Task<OrganizerRequestResult> SubmitRequestAsync(string userId);
    Task<OrganizerRequestResult> ApproveRequestAsync(int requestId, string reviewerId);
    Task<OrganizerRequestResult> RejectRequestAsync(int requestId, string reviewerId);

    // New: the admin needs a list of requests waiting for a decision.
    Task<IReadOnlyList<OrganizerRequestDto>> GetPendingRequestsAsync();

    Task<OrganizerRequestStatusDto> GetMyStatusAsync(string userId);

}