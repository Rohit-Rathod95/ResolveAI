using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.TicketMessages;
using ResolveAI.Application.Interfaces.Services;

namespace ResolveAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets/{ticketId:guid}/messages")]
public class TicketMessagesController : ControllerBase
{
    private readonly ITicketMessageService _messageService;

    public TicketMessagesController(
        ITicketMessageService messageService)
    {
        _messageService = messageService;
    }

    [HttpPost]
    public async Task<ActionResult<TicketMessageResponse>> Create(
        Guid ticketId,
        CreateTicketMessageRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _messageService.CreateAsync(
            ticketId,
            request,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            message);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TicketMessageResponse>>> GetAll(
        Guid ticketId,
        [FromQuery] TicketMessageQueryRequest request,
        CancellationToken cancellationToken)
    {
        var messages = await _messageService.GetAllAsync(
            ticketId,
            request,
            cancellationToken);

        return Ok(messages);
    }
}