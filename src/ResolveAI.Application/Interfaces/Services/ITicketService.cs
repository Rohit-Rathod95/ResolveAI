using ResolveAI.Application.DTOs.Tickets;
using ResolveAI.Application.DTOs.Common;

namespace ResolveAI.Application.Interfaces.Services;

public interface ITicketService
{
    Task<TicketResponse> CreateAsync(
        CreateTicketRequest request,
        CancellationToken cancellationToken = default);

    Task<TicketResponse?> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> AssignAsync(
        Guid ticketId,
        AssignTicketRequest request,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> ChangeStatusAsync(
        Guid ticketId,
        ChangeTicketStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> ChangePriorityAsync(
        Guid ticketId,
        ChangeTicketPriorityRequest request,
        CancellationToken cancellationToken = default);


    Task<PagedResult<TicketResponse>> GetAllAsync(
    TicketQueryRequest request,
    CancellationToken cancellationToken = default);
}