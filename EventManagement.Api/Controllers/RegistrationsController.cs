using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/registrations")]
public class RegistrationsController(IRegistrationService registrationService) : ControllerBase
{
    // TEMPORARY: replaced by the logged-in user once JWT is added.
    private const string TempUserId = "e983cecb-4b4c-4e8c-87c1-6d80adeec20a";

    [HttpPost]
    public async Task<IActionResult> Register(int eventId)
    {
        var result = await registrationService.RegisterAsync(eventId, TempUserId);
        return ToActionResult(result, eventId);
    }

    [HttpDelete]
    public async Task<IActionResult> Cancel(int eventId)
    {
        var result = await registrationService.CancelAsync(eventId, TempUserId);
        return ToActionResult(result, eventId);
    }

    private IActionResult ToActionResult(RegistrationResult result, int eventId)
    {
        return result switch
        {
            RegistrationResult.Success => NoContent(),
            RegistrationResult.Waitlisted => Accepted(new { status = "Waitlisted" }),
            RegistrationResult.EventNotFound => NotFound(new ProblemDetails
            {
                Title = "Event not found",
                Detail = $"No event with id {eventId}."
            }),
            RegistrationResult.RegistrationNotFound => NotFound(new ProblemDetails
            {
                Title = "Registration not found",
                Detail = "You have no active registration for this event."
            }),
            RegistrationResult.EventNotOpen => Conflict(new ProblemDetails
            {
                Title = "Event not open",
                Detail = "Registration is only possible for published events."
            }),
            RegistrationResult.AlreadyRegistered => Conflict(new ProblemDetails
            {
                Title = "Already registered",
                Detail = "You are already registered for this event."
            }),
            RegistrationResult.OrganizerCannotRegister => StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Title = "Forbidden",
                Detail = "Organizers cannot register for their own event."
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}