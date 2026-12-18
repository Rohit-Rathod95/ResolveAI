using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Auth;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using ResolveAI.Application.Interfaces.Security;

namespace ResolveAI.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        RegisterOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response =
                await _authService.RegisterOrganizationAsync(
                    request, cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _authService.LoginAsync(
                request, cancellationToken);

            return Ok(response);
        }
        catch (AuthenticationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [Authorize]
[HttpGet("me")]
public IActionResult Me(
    [FromServices] ICurrentUser currentUser)
{
    return Ok(new
    {
        currentUser.UserId,
        currentUser.OrganizationId,
        currentUser.Role,
        currentUser.IsAuthenticated
    });
}
}