using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.DTOs.TicketMessages;

namespace ResolveAI.Application.Interfaces.Services;

public interface ITicketMessageService
{
    Task<TicketMessageResponse> CreateAsync(
        Guid ticketId,
        CreateTicketMessageRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TicketMessageResponse>> GetAllAsync(
        Guid ticketId,
        TicketMessageQueryRequest request,
        CancellationToken cancellationToken = default);
}