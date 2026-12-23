using ResolveAI.Application.DTOs.AI;
using ResolveAI.Application.DTOs.Common;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces.AI;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Security;

namespace ResolveAI.Application.Services;

public sealed class TicketAnalysisService
    : ITicketAnalysisService
{
    private readonly ITicketRepository _tickets;

    private readonly ITicketAnalysisRepository _analyses;

    private readonly IOrganizationMembershipRepository
        _memberships;

    private readonly ITicketAIProvider _aiProvider;

    private readonly ICurrentUser _currentUser;

    private readonly IUnitOfWork _unitOfWork;

    public TicketAnalysisService(
        ITicketRepository tickets,
        ITicketAnalysisRepository analyses,
        IOrganizationMembershipRepository memberships,
        ITicketAIProvider aiProvider,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _tickets = tickets;
        _analyses = analyses;
        _memberships = memberships;
        _aiProvider = aiProvider;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<TicketAnalysisResponse> AnalyzeAsync(
    Guid ticketId,
    CancellationToken cancellationToken = default)
{
    EnsureSupportStaff();

    await EnsureActiveMembershipAsync(cancellationToken);

    var ticket = await GetAuthorizedTicketAsync(
        ticketId,
        cancellationToken);

    EnsureTicketCanBeAnalyzed(ticket);

    var originalTitle = ticket.Title;
    var originalDescription = ticket.Description;

    var request = new TicketAIRequest(
        originalTitle,
        originalDescription);

    // External network call outside the database transaction.
    var aiResult = await _aiProvider.AnalyzeAsync(
        request,
        cancellationToken);

    TicketAnalysisResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveMembershipAsync(ct);

            var currentTicket =
                await GetAuthorizedTicketAsync(ticketId, ct);

            EnsureTicketCanBeAnalyzed(currentTicket);

            if (currentTicket.Title != originalTitle
                || currentTicket.Description != originalDescription)
            {
                throw new ConflictException(
                    "Ticket content changed during AI analysis. " +
                    "Please generate a new analysis.");
            }

            var analysis = new TicketAnalysis(
                currentTicket.OrganizationId,
                currentTicket.Id,
                aiResult.Category,
                aiResult.RecommendedPriority,
                aiResult.Sentiment,
                aiResult.Summary,
                aiResult.RecommendedAction,
                aiResult.ConfidenceScore,
                aiResult.Provider,
                aiResult.Model,
                aiResult.PromptVersion);

            await _analyses.AddAsync(analysis, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            response = MapToResponse(analysis);
        },
        cancellationToken);

    return response!;
}

public async Task<TicketAnalysisResponse> GetLatestAsync(
    Guid ticketId,
    CancellationToken cancellationToken = default)
{
    EnsureSupportStaff();

    TicketAnalysisResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveMembershipAsync(ct);

            await GetAuthorizedTicketAsync(ticketId, ct);

            var analysis = await _analyses.GetLatestAsync(
                _currentUser.OrganizationId,
                ticketId,
                ct);

            if (analysis is null)
            {
                throw new NotFoundException(
                    "No AI analysis exists for this ticket.");
            }

            response = MapToResponse(analysis);
        },
        cancellationToken);

    return response!;
}

public async Task<PagedResult<TicketAnalysisResponse>>
    GetHistoryAsync(
        Guid ticketId,
        TicketAnalysisQueryRequest request,
        CancellationToken cancellationToken = default)
{
    EnsureSupportStaff();

    if (request.Page < 1
        || request.Page > 100000
        || request.PageSize < 1
        || request.PageSize > 100)
    {
        throw new ArgumentException(
            "Invalid pagination parameters.");
    }

    PagedResult<TicketAnalysisResponse>? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveMembershipAsync(ct);

            await GetAuthorizedTicketAsync(ticketId, ct);

            var result = await _analyses.GetHistoryAsync(
                _currentUser.OrganizationId,
                ticketId,
                request.Page,
                request.PageSize,
                ct);

            response = new PagedResult<TicketAnalysisResponse>
            {
                Items = result.Items
                    .Select(MapToResponse)
                    .ToList(),

                Page = result.Page,

                PageSize = result.PageSize,

                TotalCount = result.TotalCount
            };
        },
        cancellationToken);

    return response!;
}

private void EnsureSupportStaff()
{
    if (!_currentUser.IsAuthenticated)
    {
        throw new UnauthorizedAccessException(
            "Authentication is required.");
    }

    if (_currentUser.Role != nameof(UserRole.Admin)
        && _currentUser.Role != nameof(UserRole.Agent))
    {
        throw new ForbiddenException(
            "Only support staff can access AI analysis.");
    }
}

private async Task EnsureActiveMembershipAsync(
    CancellationToken cancellationToken)
{
    var isActive = _currentUser.Role switch
    {
        nameof(UserRole.Admin) =>
            await _memberships.IsActiveAdminAsync(
                _currentUser.OrganizationId,
                _currentUser.UserId,
                cancellationToken),

        nameof(UserRole.Agent) =>
            await _memberships.IsActiveAgentAsync(
                _currentUser.OrganizationId,
                _currentUser.UserId,
                cancellationToken),

        _ => false
    };

    if (!isActive)
    {
        throw new ForbiddenException(
            "Your organization membership is not authorized.");
    }
}

private async Task<Ticket> GetAuthorizedTicketAsync(
    Guid ticketId,
    CancellationToken cancellationToken)
{
    var ticket = await _tickets.GetReadOnlyByIdAsync(
        _currentUser.OrganizationId,
        ticketId,
        cancellationToken);

    if (ticket is null)
    {
        throw new NotFoundException("Ticket not found.");
    }

    if (_currentUser.Role == nameof(UserRole.Admin))
    {
        return ticket;
    }

    if (_currentUser.Role == nameof(UserRole.Agent)
        && ticket.AssignedAgentId == _currentUser.UserId)
    {
        return ticket;
    }

    throw new NotFoundException("Ticket not found.");
}

private static void EnsureTicketCanBeAnalyzed(
    Ticket ticket)
{
    if (ticket.Status == TicketStatus.Closed)
    {
        throw new ConflictException(
            "Closed tickets cannot generate new AI analyses.");
    }
}

private static TicketAnalysisResponse MapToResponse(
    TicketAnalysis analysis)
{
    return new TicketAnalysisResponse
    {
        Id = analysis.Id,

        OrganizationId = analysis.OrganizationId,

        TicketId = analysis.TicketId,

        Category = analysis.Category.ToString(),

        RecommendedPriority =
            analysis.RecommendedPriority.ToString(),

        Sentiment = analysis.Sentiment.ToString(),

        Summary = analysis.Summary,

        RecommendedAction = analysis.RecommendedAction,

        ConfidenceScore = analysis.ConfidenceScore,

        Provider = analysis.Provider,

        Model = analysis.Model,

        PromptVersion = analysis.PromptVersion,

        ReviewStatus = analysis.ReviewStatus.ToString(),

        ReviewedByUserId = analysis.ReviewedByUserId,

        ReviewedAt = analysis.ReviewedAt,

        CreatedAt = analysis.CreatedAt,

        UpdatedAt = analysis.UpdatedAt
    };
}
}