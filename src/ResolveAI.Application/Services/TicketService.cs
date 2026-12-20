using ResolveAI.Application.DTOs.Tickets;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;
using ResolveAI.Application.DTOs.Common;

namespace ResolveAI.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _tickets;
    private readonly IUserRepository _users;
    private readonly IOrganizationMembershipRepository _memberships;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(
        ITicketRepository tickets,
        IUserRepository users,
        IOrganizationMembershipRepository memberships,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _tickets = tickets;
        _users = users;
        _memberships = memberships;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<TicketResponse> CreateAsync(
        CreateTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var title = request.Title.Trim();
        var description = request.Description.Trim();

        if (title.Length < 5 || title.Length > 250)
        {
            throw new ArgumentException(
                "Title must contain 5 to 250 characters.");
        }

        if (description.Length < 10 || description.Length > 5000)
        {
            throw new ArgumentException(
                "Description must contain 10 to 5000 characters.");
        }

        var ticket = new Ticket(
            _currentUser.OrganizationId,
            _currentUser.UserId,
            title,
            description);

        await _tickets.AddAsync(ticket, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(ticket);
    }

    public async Task<TicketResponse?> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var ticket = await _tickets.GetByIdAsync(
            _currentUser.OrganizationId,
            ticketId,
            cancellationToken);

        if (ticket is null || !CanViewTicket(ticket))
        {
            return null;
        }

        return MapToResponse(ticket);
    }

    private void EnsureAuthenticated()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new AuthenticationException(
                "Authentication is required.");
        }
    }

    private bool CanViewTicket(Ticket ticket)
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

    private static TicketResponse MapToResponse(Ticket ticket)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            OrganizationId = ticket.OrganizationId,
            CustomerId = ticket.CustomerId,
            AssignedAgentId = ticket.AssignedAgentId,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status.ToString(),
            Priority = ticket.Priority.ToString(),
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            ResolvedAt = ticket.ResolvedAt,
            ClosedAt = ticket.ClosedAt
        };
    }

    // Temporary methods for upcoming phases.

    public async Task<TicketResponse> AssignAsync(
    Guid ticketId,
    AssignTicketRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureAdmin();

    if (request.AgentId is not Guid agentId ||
        agentId == Guid.Empty)
    {
        throw new ArgumentException(
            "A valid agent ID is required.");
    }

    TicketResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(async ct =>
    {
        await EnsureActiveAdminAsync(ct);

        var ticket = await GetRequiredTicketAsync(
            ticketId, ct);

        var isEligibleAgent = await _memberships
            .IsActiveAgentAsync(
                _currentUser.OrganizationId,
                agentId,
                ct);

        if (!isEligibleAgent)
        {
            throw new ConflictException(
                "The selected user is not an active agent " +
                "in this organization.");
        }

        ticket.AssignAgent(agentId);

        await _unitOfWork.SaveChangesAsync(ct);

        response = MapToResponse(ticket);

    }, cancellationToken);

    return response!;
}

    public async Task<TicketResponse> ChangeStatusAsync(
    Guid ticketId,
    ChangeTicketStatusRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureSupportStaff();

    if (request.Status is not TicketStatus newStatus ||
        !Enum.IsDefined(newStatus))
    {
        throw new ArgumentException("Invalid ticket status.");
    }

    TicketResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(async ct =>
    {
        var ticket = await GetRequiredTicketAsync(ticketId, ct);

        await EnsureCanModifyTicketAsync(ticket, ct);

        if (ticket.Status != newStatus &&
            newStatus == TicketStatus.InProgress)
        {
            if (ticket.AssignedAgentId is not Guid agentId ||
                !await _memberships.IsActiveAgentAsync(
                    _currentUser.OrganizationId,
                    agentId,
                    ct))
            {
                throw new ConflictException(
                    "An active agent must be assigned.");
            }
        }

        ticket.ChangeStatus(newStatus);

        await _unitOfWork.SaveChangesAsync(ct);

        response = MapToResponse(ticket);

    }, cancellationToken);

    return response!;
}

public async Task<TicketResponse> ChangePriorityAsync(
    Guid ticketId,
    ChangeTicketPriorityRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureSupportStaff();

    if (request.Priority is not TicketPriority newPriority ||
        !Enum.IsDefined(newPriority))
    {
        throw new ArgumentException("Invalid ticket priority.");
    }

    TicketResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(async ct =>
    {
        var ticket = await GetRequiredTicketAsync(ticketId, ct);

        await EnsureCanModifyTicketAsync(ticket, ct);

        ticket.ChangePriority(newPriority);

        await _unitOfWork.SaveChangesAsync(ct);

        response = MapToResponse(ticket);

    }, cancellationToken);

    return response!;
}
    private void EnsureAdmin()
{
    EnsureAuthenticated();

    if (_currentUser.Role != nameof(UserRole.Admin))
    {
        throw new ForbiddenException(
            "Administrator access is required.");
    }
}


private async Task EnsureActiveAdminAsync(
    CancellationToken cancellationToken)
{
    EnsureAdmin();

    var isActiveAdmin = await _memberships.IsActiveAdminAsync(
        _currentUser.OrganizationId,
        _currentUser.UserId,
        cancellationToken);

    if (!isActiveAdmin)
    {
        throw new ForbiddenException(
            "Active administrator access is required.");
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

public async Task<PagedResult<TicketResponse>> GetAllAsync(
    TicketQueryRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureAuthenticated();

    if (!Enum.TryParse<UserRole>(
            _currentUser.Role, out var role) ||
        !Enum.IsDefined(role))
    {
        throw new ForbiddenException(
            "Invalid user role.");
    }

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

    if (request.SortOrder is not ("asc" or "desc"))
    {
        throw new ArgumentException(
            "Invalid sort order.");
    }

    var result = await _tickets.GetPagedAsync(
        _currentUser.OrganizationId,
        _currentUser.UserId,
        role,
        request,
        cancellationToken);

    return new PagedResult<TicketResponse>
    {
        Items = result.Items
            .Select(MapToResponse)
            .ToList(),

        Page = result.Page,

        PageSize = result.PageSize,

        TotalCount = result.TotalCount
    };
}

private void EnsureSupportStaff()
{
    EnsureAuthenticated();

    if (_currentUser.Role != nameof(UserRole.Admin) &&
        _currentUser.Role != nameof(UserRole.Agent))
    {
        throw new ForbiddenException(
            "Support staff access is required.");
    }
}

private async Task EnsureCanModifyTicketAsync(
    Ticket ticket,
    CancellationToken cancellationToken)
{
    EnsureSupportStaff();

    if (ticket.OrganizationId != _currentUser.OrganizationId)
    {
        throw new NotFoundException("Ticket not found.");
    }

    if (_currentUser.Role == nameof(UserRole.Admin))
    {
        await EnsureActiveAdminAsync(cancellationToken);
        return;
    }

    if (ticket.AssignedAgentId != _currentUser.UserId)
    {
        if (!CanViewTicket(ticket))
        {
            throw new NotFoundException("Ticket not found.");
        }

        throw new ForbiddenException(
            "You can only modify tickets assigned to you.");
    }

    var isActiveAgent = await _memberships.IsActiveAgentAsync(
        _currentUser.OrganizationId,
        _currentUser.UserId,
        cancellationToken);

    if (!isActiveAgent)
    {
        throw new ForbiddenException(
            "Active agent access is required.");
    }
}

}