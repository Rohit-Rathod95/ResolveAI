using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.TicketMessages;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.Services;

public class TicketMessageService : ITicketMessageService
{
    private readonly ITicketMessageRepository _messages;
    private readonly ITicketRepository _tickets;
    private readonly IUserRepository _users;
    private readonly IOrganizationMembershipRepository _memberships;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public TicketMessageService(
        ITicketMessageRepository messages,
        ITicketRepository tickets,
        IUserRepository users,
        IOrganizationMembershipRepository memberships,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _messages = messages;
        _tickets = tickets;
        _users = users;
        _memberships = memberships;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    private void EnsureAuthenticated()
{
    if (!_currentUser.IsAuthenticated)
    {
        throw new AuthenticationException(
            "Authentication is required.");
    }
}

private async Task<Ticket> GetRequiredTicketAsync(
    Guid ticketId,
    CancellationToken cancellationToken)
{
    var ticket = await _tickets.GetByIdAsync(
        _currentUser.OrganizationId,
        ticketId,
        cancellationToken);

    if (ticket is null)
    {
        throw new NotFoundException("Ticket not found.");
    }

    return ticket;
}
private bool CanAccessTicket(Ticket ticket)
{
    if (ticket.OrganizationId != _currentUser.OrganizationId)
    {
        return false;
    }

    return _currentUser.Role switch
    {
        nameof(UserRole.Admin) => true,

        nameof(UserRole.Agent) =>
            ticket.AssignedAgentId == _currentUser.UserId ||
            ticket.CustomerId == _currentUser.UserId,

        nameof(UserRole.Customer) =>
            ticket.CustomerId == _currentUser.UserId,

        _ => false
    };
} 
private bool CanAccessInternalNotes(Ticket ticket)
{
    if (ticket.OrganizationId != _currentUser.OrganizationId)
    {
        return false;
    }

    return _currentUser.Role switch
    {
        nameof(UserRole.Admin) => true,

        nameof(UserRole.Agent) =>
            ticket.AssignedAgentId == _currentUser.UserId,

        _ => false
    };
}
private async Task EnsureActiveMembershipAsync(
    CancellationToken cancellationToken)
{
    var organizationId = _currentUser.OrganizationId;
    var userId = _currentUser.UserId;

    bool isActive;

    switch (_currentUser.Role)
    {
        case nameof(UserRole.Admin):
            isActive = await _memberships.IsActiveAdminAsync(
                organizationId, userId, cancellationToken);
            break;

        case nameof(UserRole.Agent):
            isActive = await _memberships.IsActiveAgentAsync(
                organizationId, userId, cancellationToken);
            break;

        case nameof(UserRole.Customer):
            isActive = await _memberships.IsActiveCustomerAsync(
                organizationId, userId, cancellationToken);
            break;

        default:
            isActive = false;
            break;
    }

    if (!isActive)
    {
        throw new ForbiddenException(
            "Active organization membership is required.");
    }
}

public async Task<TicketMessageResponse> CreateAsync(
    Guid ticketId,
    CreateTicketMessageRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureAuthenticated();

    var content = request.Content?.Trim();

    if (string.IsNullOrWhiteSpace(content) ||
        content.Length > 10000)
    {
        throw new ArgumentException(
            "Message must contain 1 to 10000 characters.");
    }

    TicketMessageResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(async ct =>
    {
        await EnsureActiveMembershipAsync(ct);

        var ticket = await GetRequiredTicketAsync(
            ticketId, ct);

        if (!CanAccessTicket(ticket))
        {
            throw new NotFoundException(
                "Ticket not found.");
        }

        if (request.IsInternal &&
            !CanAccessInternalNotes(ticket))
        {
            throw new ForbiddenException(
                "You cannot create internal notes.");
        }

        if (ticket.Status == TicketStatus.Closed)
        {
            throw new ConflictException(
                "Cannot send messages to a closed ticket.");
        }

        var sender = await _users.GetByIdAsync(
            _currentUser.UserId, ct);

        if (sender is null)
        {
            throw new AuthenticationException(
                "Sender account not found.");
        }

        var message = new TicketMessage(
            ticket.Id,
            _currentUser.UserId,
            content,
            request.IsInternal);

        await _messages.AddAsync(message, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        response = MapToResponse(
            message, sender.FullName);

    }, cancellationToken);

    return response!;
}

private static TicketMessageResponse MapToResponse(
    TicketMessage message,
    string senderName)
{
    return new TicketMessageResponse
    {
        Id = message.Id,
        TicketId = message.TicketId,
        SenderId = message.SenderId,
        SenderName = senderName,
        Content = message.Content,
        IsInternal = message.IsInternal,
        CreatedAt = message.CreatedAt
    };
}

public async Task<PagedResult<TicketMessageResponse>> GetAllAsync(
    Guid ticketId,
    TicketMessageQueryRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureAuthenticated();

    if (request.Page < 1 || request.Page > 100000)
    {
        throw new ArgumentException(
            "Invalid page number.");
    }

    if (request.PageSize < 1 || request.PageSize > 100)
    {
        throw new ArgumentException(
            "Page size must be between 1 and 100.");
    }

    PagedResult<TicketMessageResponse>? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(async ct =>
    {
        await EnsureActiveMembershipAsync(ct);

        var ticket = await GetRequiredTicketAsync(
            ticketId, ct);

        if (!CanAccessTicket(ticket))
        {
            throw new NotFoundException(
                "Ticket not found.");
        }

        var includeInternal = CanAccessInternalNotes(ticket);

        var result = await _messages.GetPagedAsync(
            _currentUser.OrganizationId,
            ticketId,
            includeInternal,
            request.Page,
            request.PageSize,
            ct);

        response = new PagedResult<TicketMessageResponse>
        {
            Items = result.Items
                .Select(m => MapToResponse(
                    m, m.Sender.FullName))
                .ToList(),

            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

    }, cancellationToken);

    return response!;
}


}