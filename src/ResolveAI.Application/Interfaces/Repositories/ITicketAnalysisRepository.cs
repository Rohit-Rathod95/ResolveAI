using ResolveAI.Application.DTOs.Common;
using ResolveAI.Domain.Entities;

namespace ResolveAI.Application.Interfaces.Repositories;

public interface ITicketAnalysisRepository
{
    Task AddAsync(
        TicketAnalysis analysis,
        CancellationToken cancellationToken = default);

    Task<TicketAnalysis?> GetByIdAsync(
        Guid organizationId,
        Guid ticketId,
        Guid analysisId,
        CancellationToken cancellationToken = default);

    Task<TicketAnalysis?> GetLatestAsync(
        Guid organizationId,
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TicketAnalysis>> GetHistoryAsync(
        Guid organizationId,
        Guid ticketId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}