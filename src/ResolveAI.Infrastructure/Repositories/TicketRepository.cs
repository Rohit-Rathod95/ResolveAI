using Microsoft.EntityFrameworkCore;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Entities;
using ResolveAI.Infrastructure.Persistence;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.Tickets;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(
        Guid organizationId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .FirstOrDefaultAsync(
                t => t.OrganizationId == organizationId &&
                     t.Id == ticketId,
                cancellationToken);
    }

    public async Task<Ticket?> GetReadOnlyByIdAsync(
        Guid organizationId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(
                ticket =>
                    ticket.Id == ticketId
                    && ticket.OrganizationId == organizationId,
                cancellationToken);
    }

    public async Task AddAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(
            ticket,
            cancellationToken);
    }


    public async Task<PagedResult<Ticket>> GetPagedAsync(
    Guid organizationId,
    Guid userId,
    UserRole role,
    TicketQueryRequest request,
    CancellationToken cancellationToken = default)
{
    IQueryable<Ticket> query = _context.Tickets
        .AsNoTracking()
        .Where(t => t.OrganizationId == organizationId);

    // Resource-level authorization
    query = role switch
    {
        UserRole.Admin => query,

        UserRole.Agent => query.Where(t =>
            t.AssignedAgentId == userId ||
            t.CustomerId == userId),

        UserRole.Customer => query.Where(t =>
            t.CustomerId == userId),

        _ => query.Where(t => false)
    };

    // Search
    if (!string.IsNullOrWhiteSpace(request.Search))
    {
        var search = request.Search.Trim();

        query = query.Where(t =>
            t.Title.Contains(search) ||
            t.Description.Contains(search));
    }

    // Status filter
    if (request.Status.HasValue)
    {
        query = query.Where(t =>
            t.Status == request.Status.Value);
    }

    // Priority filter
    if (request.Priority.HasValue)
    {
        query = query.Where(t =>
            t.Priority == request.Priority.Value);
    }

    // Assigned agent filter
    if (request.AssignedAgentId.HasValue)
    {
        query = query.Where(t =>
            t.AssignedAgentId ==
            request.AssignedAgentId.Value);
    }

    // Count after authorization and filtering
    var totalCount = await query.CountAsync(
        cancellationToken);

    // Stable sorting
    query = request.SortOrder == "asc"
        ? query.OrderBy(t => t.CreatedAt)
               .ThenBy(t => t.Id)
        : query.OrderByDescending(t => t.CreatedAt)
               .ThenByDescending(t => t.Id);

    // Pagination
    var tickets = await query
        .Skip((request.Page - 1) * request.PageSize)
        .Take(request.PageSize)
        .ToListAsync(cancellationToken);

    return new PagedResult<Ticket>
    {
        Items = tickets,
        Page = request.Page,
        PageSize = request.PageSize,
        TotalCount = totalCount
    };
}
}