using System.Security.Claims;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using EventManagement.Shared.Common;
using EventManagement.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController(IEventService eventService, ICategoryService categoryService) : ControllerBase
{
    // The logged-in user's id, from the JWT "NameIdentifier" claim.
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("NameIdentifier claim is missing.");

    // Admins can manage any event; the service checks this flag.
    private bool IsAdmin => User.IsInRole("Admin");

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll([FromQuery] EventFilter filter)
    {
        var events = await eventService.GetFilteredEventsAsync(filter);
        return Ok(events);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        // Anonymous visitors send no token, so there is no NameIdentifier claim.
        // FindFirstValue returns null in that case instead of throwing.
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var ev = await eventService.GetPublishedEventAsync(id, currentUserId);

        if (ev is null)
            return NotFound(new ProblemDetails { Title = "Event not found", Detail = $"No event with id {id}." });

        return Ok(ev);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(EventUpsertDto dto)
    {
        if (!await categoryService.ExistsAsync(dto.CategoryId))
        {
            ModelState.AddModelError(nameof(dto.CategoryId), "Category does not exist.");
            return ValidationProblem(ModelState);
        }

        var created = await eventService.CreateEventAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    [Authorize(Roles = "Organizer,Admin")]
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> GetForEdit(int id)
    {
        var (result, dto) = await eventService.GetEditableEventAsync(id, CurrentUserId, IsAdmin);

        if (result != EventOperationResult.Success || dto is null)
            return ToActionResult(result, id);

        return Ok(dto);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EventUpsertDto dto)
    {
        if (!await categoryService.ExistsAsync(dto.CategoryId))
        {
            ModelState.AddModelError(nameof(dto.CategoryId), "Category does not exist.");
            return ValidationProblem(ModelState);
        }

        var result = await eventService.UpdateEventAsync(id, dto, CurrentUserId, IsAdmin);
        return ToActionResult(result, id);
    }
    [Authorize(Roles = "Organizer,Admin")]
    [HttpPut("{id:int}/end-date")]
    public async Task<IActionResult> ExtendEndDate(int id, ExtendEndDateDto dto)
    {
        var result = await eventService.ExtendEndDateAsync(id, dto.EndDate, CurrentUserId, IsAdmin);
        return ToActionResult(result, id);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpPost("{id:int}/publish")]
    public async Task<IActionResult> Publish(int id)
    {
        var result = await eventService.PublishEventAsync(id, CurrentUserId, IsAdmin);
        return ToActionResult(result, id);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await eventService.CancelEventAsync(id, CurrentUserId, IsAdmin);
        return ToActionResult(result, id);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await eventService.DeleteEventAsync(id, CurrentUserId, IsAdmin);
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
            EventOperationResult.InvalidEndDate => BadRequest(new ProblemDetails
            {
                Title = "Invalid end date",
                Detail = "The new end date must be later than the current end date and in the future."
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}