using System.Security.Claims;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/organizer-requests")]
[Authorize]
public class OrganizerRequestsController(IOrganizerRequestService requestService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit()
    {
        var result = await requestService.SubmitRequestAsync(GetUserId());

        return result switch
        {
            OrganizerRequestResult.Success => Accepted(),
            OrganizerRequestResult.AlreadyPending => Problem(title: "A request is already pending.", statusCode: 409),
            OrganizerRequestResult.AlreadyOrganizer => Problem(title: "You are already an organizer.", statusCode: 409),
            OrganizerRequestResult.NotFound => Problem(title: "User not found.", statusCode: 404),
            OrganizerRequestResult.InvalidState => Problem(title: "The request is in an invalid state.", statusCode: 409),
            _ => Problem(statusCode: 500)
        };
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPending()
    {
        var requests = await requestService.GetPendingRequestsAsync();
        return Ok(requests);
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await requestService.ApproveRequestAsync(id, GetUserId());
        return ToDecisionResult(result);
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(int id)
    {
        var result = await requestService.RejectRequestAsync(id, GetUserId());
        return ToDecisionResult(result);
    }

    private IActionResult ToDecisionResult(OrganizerRequestResult result) => result switch
    {
        OrganizerRequestResult.Success => NoContent(),
        OrganizerRequestResult.NotFound => Problem(title: "Organizer request not found.", statusCode: 404),
        OrganizerRequestResult.InvalidState => Problem(title: "The request has already been reviewed.", statusCode: 409),
        _ => Problem(statusCode: 500)
    };

    // [Authorize] guarantees the claim exists, so the null-forgiving operator is safe here.
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET api/organizer-requests/mine
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var status = await requestService.GetMyStatusAsync(GetUserId());
        return Ok(status);
    }
}