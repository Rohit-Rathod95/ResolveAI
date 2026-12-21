using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.Tickets;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create(
        CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ticket);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TicketResponse>>> GetAll(
        [FromQuery] TicketQueryRequest request,
        CancellationToken cancellationToken)
    {
        var tickets = await _ticketService.GetAllAsync(
            request, cancellationToken);

        return Ok(tickets);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetByIdAsync(
            id, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException("Ticket not found.");
        }

        return Ok(ticket);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPatch("{id:guid}/assign")]
    public async Task<ActionResult<TicketResponse>> Assign(
        Guid id,
        AssignTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.AssignAsync(
            id, request, cancellationToken);

        return Ok(ticket);
    }

    [Authorize(Policy = "SupportStaff")]
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(
        Guid id,
        ChangeTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.ChangeStatusAsync(
            id, request, cancellationToken);

        return Ok(ticket);
    }

    [Authorize(Policy = "SupportStaff")]
    [HttpPatch("{id:guid}/priority")]
    public async Task<ActionResult<TicketResponse>> ChangePriority(
        Guid id,
        ChangeTicketPriorityRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.ChangePriorityAsync(
            id, request, cancellationToken);

        return Ok(ticket);
    }
}