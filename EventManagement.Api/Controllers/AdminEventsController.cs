using System.ComponentModel.DataAnnotations;
using EventManagement.Services.Interfaces;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/admin/events")]
[Authorize(Roles = "Admin")]
public class AdminEventsController(IEventService eventService) : ControllerBase
{
    // GET api/admin/events?pageNumber=1&pageSize=10
    // Lists all events, whatever their status or organizer.
    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll(
        [FromQuery][Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery][Range(1, 100)] int pageSize = 10)
    {
        var result = await eventService.GetAllEventsForAdminAsync(pageNumber, pageSize);
        return Ok(result);
    }
}
