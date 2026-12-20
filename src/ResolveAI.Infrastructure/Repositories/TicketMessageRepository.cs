using Microsoft.EntityFrameworkCore;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Entities;
using ResolveAI.Infrastructure.Persistence;

namespace ResolveAI.Infrastructure.Repositories;

public class TicketMessageRepository
    : ITicketMessageRepository
{
    private readonly AppDbContext _context;

    public TicketMessageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        TicketMessage message,
        CancellationToken cancellationToken = default)
    {
        await _context.TicketMessages.AddAsync(
            message,
            cancellationToken);
    }

    public async Task<PagedResult<TicketMessage>> GetPagedAsync(
        Guid organizationId,
        Guid ticketId,
        bool includeInternal,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TicketMessage> query =
            _context.TicketMessages
                .AsNoTracking()
                .Where(m =>
                    m.TicketId == ticketId &&
                    m.Ticket.OrganizationId == organizationId);

        if (!includeInternal)
        {
            query = query.Where(m => !m.IsInternal);
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var messages = await query
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TicketMessage>
        {
            Items = messages,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}