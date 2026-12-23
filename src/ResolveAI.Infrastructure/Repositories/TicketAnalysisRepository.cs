using Microsoft.EntityFrameworkCore;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Entities;
using ResolveAI.Infrastructure.Persistence;

namespace ResolveAI.Infrastructure.Repositories;

public class TicketAnalysisRepository
    : ITicketAnalysisRepository
{
    private readonly AppDbContext _context;

    public TicketAnalysisRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        TicketAnalysis analysis,
        CancellationToken cancellationToken = default)
    {
        await _context.TicketAnalyses.AddAsync(
            analysis,
            cancellationToken);
    }

    public async Task<TicketAnalysis?> GetByIdAsync(
        Guid organizationId,
        Guid ticketId,
        Guid analysisId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketAnalyses
            .FirstOrDefaultAsync(
                a => a.OrganizationId == organizationId
                    && a.TicketId == ticketId
                    && a.Id == analysisId,
                cancellationToken);
    }

    public async Task<TicketAnalysis?> GetLatestAsync(
        Guid organizationId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketAnalyses
            .AsNoTracking()
            .Where(a =>
                a.OrganizationId == organizationId
                && a.TicketId == ticketId)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<TicketAnalysis>>
        GetHistoryAsync(
            Guid organizationId,
            Guid ticketId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
    {
        if (page < 1 || page > 100000)
            throw new ArgumentOutOfRangeException(
                nameof(page));

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(
                nameof(pageSize));

        var query = _context.TicketAnalyses
            .AsNoTracking()
            .Where(a =>
                a.OrganizationId == organizationId
                && a.TicketId == ticketId);

        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TicketAnalysis>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}