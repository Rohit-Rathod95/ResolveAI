using ResolveAI.Application.DTOs.AI;
using ResolveAI.Application.DTOs.Common;

namespace ResolveAI.Application.Interfaces.Services;

public interface ITicketAnalysisService
{
    Task<TicketAnalysisResponse> AnalyzeAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<TicketAnalysisResponse> GetLatestAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TicketAnalysisResponse>> GetHistoryAsync(
        Guid ticketId,
        TicketAnalysisQueryRequest request,
        CancellationToken cancellationToken = default);
}