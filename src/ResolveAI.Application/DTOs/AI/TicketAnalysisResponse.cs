namespace ResolveAI.Application.DTOs.AI;

public sealed class TicketAnalysisResponse
{
    public Guid Id { get; init; }

    public Guid OrganizationId { get; init; }

    public Guid TicketId { get; init; }

    public string Category { get; init; } = string.Empty;

    public string RecommendedPriority { get; init; }
        = string.Empty;

    public string Sentiment { get; init; } = string.Empty;

    public string Summary { get; init; } = string.Empty;

    public string RecommendedAction { get; init; }
        = string.Empty;

    public decimal ConfidenceScore { get; init; }

    public string Provider { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public string PromptVersion { get; init; }
        = string.Empty;

    public string ReviewStatus { get; init; }
        = string.Empty;

    public Guid? ReviewedByUserId { get; init; }

    public DateTime? ReviewedAt { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }
}