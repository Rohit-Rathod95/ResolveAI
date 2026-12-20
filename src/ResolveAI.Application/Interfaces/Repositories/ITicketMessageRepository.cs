using ResolveAI.Application.DTOs.Common;
using ResolveAI.Domain.Entities;

namespace ResolveAI.Application.Interfaces.Repositories;

public interface ITicketMessageRepository
{
    Task AddAsync(
        TicketMessage message,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TicketMessage>> GetPagedAsync(
        Guid organizationId,
        Guid ticketId,
        bool includeInternal,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}