using ResolveAI.Domain.Entities;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.Tickets;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(
        Guid organizationId,
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default);


    Task<PagedResult<Ticket>> GetPagedAsync(
        Guid organizationId,
        Guid userId,
        UserRole role,
        TicketQueryRequest request,
        CancellationToken cancellationToken = default);


    Task<Ticket?> GetReadOnlyByIdAsync(
    Guid organizationId,
    Guid ticketId,
    CancellationToken cancellationToken = default);
}