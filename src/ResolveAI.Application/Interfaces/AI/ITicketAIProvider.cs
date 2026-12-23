using ResolveAI.Application.DTOs.AI;

namespace ResolveAI.Application.Interfaces.AI;

public interface ITicketAIProvider
{
    Task<TicketAIResult> AnalyzeAsync(
        TicketAIRequest request,
        CancellationToken cancellationToken = default);
}