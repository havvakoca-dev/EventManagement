using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using EventManagement.Services.Interfaces;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/my-events")]
[Authorize]
public class MyEventsController(IRegistrationService registrationService, IEventService eventService) : ControllerBase
{
    // The logged-in user's id, from the JWT "NameIdentifier" claim.
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("NameIdentifier claim is missing.");

    // GET api/my-events/registrations?pageNumber=1&pageSize=10
    [HttpGet("registrations")]
    public async Task<ActionResult<PagedResult<RegistrationDto>>> GetMyRegistrations(
        [FromQuery][Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery][Range(1, 100)] int pageSize = 10)
    {
        var result = await registrationService.GetMyRegistrationsAsync(CurrentUserId, pageNumber, pageSize);
        return Ok(result);
    }

    // GET api/my-events/organized?pageNumber=1&pageSize=10
    [Authorize(Roles = "Organizer,Admin")]
    [HttpGet("organized")]
    public async Task<ActionResult<PagedResult<EventDto>>> GetMyOrganized(
        [FromQuery][Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery][Range(1, 100)] int pageSize = 10)
    {
        var result = await eventService.GetMyOrganizedEventsAsync(CurrentUserId, pageNumber, pageSize);
        return Ok(result);
    }
}