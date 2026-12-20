using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.TicketMessages;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Exceptions;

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
        try
        {
            var message = await _messageService.CreateAsync(
                ticketId,
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                message);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException)
        {
            return Forbid();
        }
        catch (AuthenticationException)
        {
            return Unauthorized();
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TicketMessageResponse>>> GetAll(
        Guid ticketId,
        [FromQuery] TicketMessageQueryRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var messages = await _messageService.GetAllAsync(
                ticketId,
                request,
                cancellationToken);

            return Ok(messages);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException)
        {
            return Forbid();
        }
        catch (AuthenticationException)
        {
            return Unauthorized();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}