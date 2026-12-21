using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Organizations;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _organizationService;
    private readonly ICurrentUser _currentUser;

    public OrganizationsController(
        IOrganizationService organizationService,
        ICurrentUser currentUser)
    {
        _organizationService = organizationService;
        _currentUser = currentUser;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id != _currentUser.OrganizationId)
        {
            throw new ForbiddenException(
                "You cannot access this organization.");
        }

        var organization = await _organizationService
            .GetByIdAsync(id, cancellationToken);

        if (organization is null)
        {
            throw new NotFoundException(
                "Organization not found.");
        }

        return Ok(organization);
    }
}