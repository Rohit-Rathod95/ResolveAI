using ResolveAI.Domain.Common;
using ResolveAI.Domain.Enums;
using ResolveAI.Domain.Exceptions;

namespace ResolveAI.Domain.Entities;

public class TicketAnalysis : BaseEntity
{
    public Guid OrganizationId { get; private set; }

    public Guid TicketId { get; private set; }

    public TicketCategory Category { get; private set; }

    public TicketPriority RecommendedPriority { get; private set; }

    public TicketSentiment Sentiment { get; private set; }

    public string Summary { get; private set; } = string.Empty;

    public string RecommendedAction { get; private set; } = string.Empty;

    public decimal ConfidenceScore { get; private set; }

    public string Provider { get; private set; } = string.Empty;

    public string Model { get; private set; } = string.Empty;

    public string PromptVersion { get; private set; } = string.Empty;

    public AnalysisReviewStatus ReviewStatus { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public Organization Organization { get; private set; } = null!;

    public Ticket Ticket { get; private set; } = null!;

    public User? ReviewedByUser { get; private set; }

    // Required by EF Core
    private TicketAnalysis()
    {
    }

    public TicketAnalysis(
        Guid organizationId,
        Guid ticketId,
        TicketCategory category,
        TicketPriority recommendedPriority,
        TicketSentiment sentiment,
        string summary,
        string recommendedAction,
        decimal confidenceScore,
        string provider,
        string model,
        string promptVersion)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException(
                "Organization ID is required.");

        if (ticketId == Guid.Empty)
            throw new DomainException(
                "Ticket ID is required.");

        if (!Enum.IsDefined(category))
            throw new DomainException(
                "Invalid ticket category.");

        if (!Enum.IsDefined(recommendedPriority))
            throw new DomainException(
                "Invalid recommended priority.");

        if (!Enum.IsDefined(sentiment))
            throw new DomainException(
                "Invalid ticket sentiment.");

        if (confidenceScore < 0 || confidenceScore > 1)
            throw new DomainException(
                "Confidence score must be between 0 and 1.");

        OrganizationId = organizationId;
        TicketId = ticketId;

        Category = category;
        RecommendedPriority = recommendedPriority;
        Sentiment = sentiment;

        Summary = ValidateText(
            summary, 2000, nameof(Summary));

        RecommendedAction = ValidateText(
            recommendedAction, 2000,
            nameof(RecommendedAction));

        ConfidenceScore = confidenceScore;

        Provider = ValidateText(
            provider, 100, nameof(Provider));

        Model = ValidateText(
            model, 150, nameof(Model));

        PromptVersion = ValidateText(
            promptVersion, 50, nameof(PromptVersion));

        ReviewStatus = AnalysisReviewStatus.Pending;
    }

    public void Approve(Guid reviewedByUserId)
    {
        CompleteReview(
            reviewedByUserId,
            AnalysisReviewStatus.Approved);
    }

    public void Reject(Guid reviewedByUserId)
    {
        CompleteReview(
            reviewedByUserId,
            AnalysisReviewStatus.Rejected);
    }

    private void CompleteReview(
        Guid reviewedByUserId,
        AnalysisReviewStatus status)
    {
        if (reviewedByUserId == Guid.Empty)
            throw new DomainException(
                "Reviewer ID is required.");

        if (ReviewStatus != AnalysisReviewStatus.Pending)
            throw new DomainException(
                "This analysis has already been reviewed.");

        ReviewStatus = status;
        ReviewedByUserId = reviewedByUserId;
        ReviewedAt = DateTime.UtcNow;

        MarkUpdated();
    }

    private static string ValidateText(
        string value,
        int maxLength,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException(
                $"{fieldName} is required.");

        value = value.Trim();

        if (value.Length > maxLength)
            throw new DomainException(
                $"{fieldName} cannot exceed " +
                $"{maxLength} characters.");

        return value;
    }
}