using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Organizations;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _service;
    private readonly ICurrentUser _currentUser;

    public OrganizationsController(
        IOrganizationService service,
        ICurrentUser currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id != _currentUser.OrganizationId)
        {
            return Forbid();
        }

        var organization = await _service.GetByIdAsync(
            id,
            cancellationToken);

        if (organization is null)
        {
            return NotFound();
        }

        return Ok(organization);
    }
}