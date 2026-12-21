using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Members;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/members")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpPost]
    public async Task<ActionResult<MemberResponse>> Create(
        CreateMemberRequest request,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = member.MembershipId },
            member);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var members = await _memberService.GetAllAsync(
            cancellationToken);

        return Ok(members);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.GetByIdAsync(
            id, cancellationToken);

        if (member is null)
        {
            throw new NotFoundException("Member not found.");
        }

        return Ok(member);
    }

    [HttpPatch("{id:guid}/role")]
    public async Task<ActionResult<MemberResponse>> ChangeRole(
        Guid id,
        ChangeMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.ChangeRoleAsync(
            id, request, cancellationToken);

        return Ok(member);
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _memberService.DeactivateAsync(
            id, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _memberService.ActivateAsync(
            id, cancellationToken);

        return NoContent();
    }
}