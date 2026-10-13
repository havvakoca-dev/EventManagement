using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using Microsoft.AspNetCore.Mvc;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController(IEventService eventService) : ControllerBase
{
    // TEMPORARY: replaced by the logged-in user once JWT is added.
    private const string TempUserId = "temp-admin";
    private const bool TempIsAdmin = true;

    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll([FromQuery] EventFilter filter)
    {
        var events = await eventService.GetFilteredEventsAsync(filter);
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var ev = await eventService.GetPublishedEventAsync(id);

        if (ev is null)
            return NotFound(new ProblemDetails { Title = "Event not found", Detail = $"No event with id {id}." });

        return Ok(ev);
    }

    [HttpPost("{id:int}/publish")]
    public async Task<IActionResult> Publish(int id)
    {
        var result = await eventService.PublishEventAsync(id, TempUserId, TempIsAdmin);
        return ToActionResult(result, id);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await eventService.CancelEventAsync(id, TempUserId, TempIsAdmin);
        return ToActionResult(result, id);
    }
    private IActionResult ToActionResult(EventOperationResult result, int id)
    {
        return result switch
        {
            EventOperationResult.Success => NoContent(),
            EventOperationResult.NotFound => NotFound(new ProblemDetails
            {
                Title = "Event not found",
                Detail = $"No event with id {id}."
            }),
            EventOperationResult.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Title = "Forbidden",
                Detail = "You are not allowed to manage this event."
            }),
            EventOperationResult.InvalidState => Conflict(new ProblemDetails
            {
                Title = "Invalid state",
                Detail = "The event's current status does not allow this action."
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await eventService.DeleteEventAsync(id, TempUserId, TempIsAdmin);
        return ToActionResult(result, id);
    }
}