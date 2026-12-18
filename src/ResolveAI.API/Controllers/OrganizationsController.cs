using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Organizations;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _service;

    public OrganizationsController(
        IOrganizationService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<OrganizationResponse>> Create(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var organization = await _service.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = organization.Id },
            organization);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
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