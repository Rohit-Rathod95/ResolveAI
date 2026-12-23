namespace ResolveAI.Infrastructure.AI.Gemini;

internal sealed class GeminiTicketAIOutput
{
    public required string Category { get; init; }

    public required string RecommendedPriority { get; init; }

    public required string Sentiment { get; init; }

    public required string Summary { get; init; }

    public required string RecommendedAction { get; init; }

    public required decimal ConfidenceScore { get; init; }
}