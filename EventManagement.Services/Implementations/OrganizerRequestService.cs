using EventManagement.Data.Entities;
using EventManagement.Data.Repositories.Interfaces;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Mapping;
using EventManagement.Services.Results;
using EventManagement.Shared.Dtos;
using EventManagement.Shared.Enums;
using Microsoft.AspNetCore.Identity;

namespace EventManagement.Services.Implementations;

public class OrganizerRequestService(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager) : IOrganizerRequestService
{
    public async Task<OrganizerRequestResult> SubmitRequestAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return OrganizerRequestResult.NotFound;

        // Someone who can already organize events does not need a request.
        if (await userManager.IsInRoleAsync(user, "Organizer") ||
            await userManager.IsInRoleAsync(user, "Admin"))
            return OrganizerRequestResult.AlreadyOrganizer;

        // The database does the filtering (the old code loaded ALL requests).
        var pending = await unitOfWork.OrganizerRequests.FindAsync(r =>
            r.UserId == userId && r.Status == RequestStatus.Pending);

        if (pending.Any())
            return OrganizerRequestResult.AlreadyPending;

        await unitOfWork.OrganizerRequests.AddAsync(new OrganizerRequest
        {
            UserId = userId,
            RequestedAt = DateTime.UtcNow,
            Status = RequestStatus.Pending
        });
        await unitOfWork.SaveChangesAsync();

        return OrganizerRequestResult.Success;
    }

    public async Task<OrganizerRequestResult> ApproveRequestAsync(int requestId, string reviewerId)
    {
        var request = await unitOfWork.OrganizerRequests.GetByIdAsync(requestId);
        if (request is null)
            return OrganizerRequestResult.NotFound;

        // Only a pending request can be decided.
        if (request.Status != RequestStatus.Pending)
            return OrganizerRequestResult.InvalidState;

        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return OrganizerRequestResult.NotFound;

        // Check first, so a retry after a failed save does not fail with "already in role".
        if (!await userManager.IsInRoleAsync(user, "Organizer"))
        {
            var roleResult = await userManager.AddToRoleAsync(user, "Organizer");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not add the Organizer role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        MarkReviewed(request, RequestStatus.Approved, reviewerId);
        await unitOfWork.SaveChangesAsync();

        return OrganizerRequestResult.Success;
    }

    public async Task<OrganizerRequestResult> RejectRequestAsync(int requestId, string reviewerId)
    {
        var request = await unitOfWork.OrganizerRequests.GetByIdAsync(requestId);
        if (request is null)
            return OrganizerRequestResult.NotFound;

        if (request.Status != RequestStatus.Pending)
            return OrganizerRequestResult.InvalidState;

        MarkReviewed(request, RequestStatus.Rejected, reviewerId);
        await unitOfWork.SaveChangesAsync();

        return OrganizerRequestResult.Success;
    }

    public async Task<IReadOnlyList<OrganizerRequestDto>> GetPendingRequestsAsync()
    {
        var requests = await unitOfWork.OrganizerRequests.GetPendingRequestsWithUserAsync();
        return requests.Select(r => r.ToDto()).ToList();
    }

    // Approve and Reject share these three lines.
    private void MarkReviewed(OrganizerRequest request, RequestStatus status, string reviewerId)
    {
        request.Status = status;
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewedByUserId = reviewerId;
        unitOfWork.OrganizerRequests.Update(request);
    }
    public async Task<OrganizerRequestStatusDto> GetMyStatusAsync(string userId)
    {
        var latest = await unitOfWork.OrganizerRequests.GetLatestForUserAsync(userId);

        return new OrganizerRequestStatusDto
        {
            Status = latest?.Status,
            RequestedAt = latest?.RequestedAt
        };
    }
}