using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using EventManagement.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateAccountRequest request)
    {
        var result = await authService.RegisterAsync(request);

        return result.Status switch
        {
            AuthStatus.Success => StatusCode(StatusCodes.Status201Created),
            AuthStatus.EmailAlreadyInUse => Conflict(new ProblemDetails
            {
                Title = "Email already in use",
                Status = StatusCodes.Status409Conflict
            }),
            AuthStatus.ValidationFailed => BadRequest(new ProblemDetails
            {
                Title = "Registration failed",
                Detail = string.Join(" ", result.Errors),
                Status = StatusCodes.Status400BadRequest
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);

        return result.Status switch
        {
            AuthStatus.Success => Ok(result.Token),
            // Same message for unknown email and wrong password.
            _ => Unauthorized(new ProblemDetails
            {
                Title = "Invalid email or password",
                Status = StatusCodes.Status401Unauthorized
            })
        };
    }
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var profile = await authService.GetProfileAsync(userId);

        return profile is null ? NotFound() : Ok(profile);
    }
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var result = await authService.ChangePasswordAsync(userId, request);

        return result.Status switch
        {
            AuthStatus.Success => NoContent(),
            AuthStatus.ValidationFailed => BadRequest(new ProblemDetails
            {
                Title = "Password change failed",
                Detail = string.Join(" ", result.Errors),
                Status = StatusCodes.Status400BadRequest
            }),
            _ => Unauthorized()
        };
    }
}
