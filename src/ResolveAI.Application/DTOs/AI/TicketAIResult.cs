using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.DTOs.AI;

public sealed record TicketAIResult(
    TicketCategory Category,
    TicketPriority RecommendedPriority,
    TicketSentiment Sentiment,
    string Summary,
    string RecommendedAction,
    decimal ConfidenceScore,
    string Provider,
    string Model,
    string PromptVersion
);