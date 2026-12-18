using ResolveAI.Domain.Common;
using ResolveAI.Domain.Enums;
using ResolveAI.Domain.Exceptions;

namespace ResolveAI.Domain.Entities;

public class Ticket : BaseEntity
{
    public Guid OrganizationId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid? AssignedAgentId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public TicketStatus Status { get; private set; }

    public TicketPriority Priority { get; private set; }

    public DateTime? ResolvedAt { get; private set; }

    public DateTime? ClosedAt { get; private set; }

    // Navigation properties
    public Organization Organization { get; private set; } = null!;

    public User Customer { get; private set; } = null!;

    public User? AssignedAgent { get; private set; }

    private Ticket() { }

    public Ticket(
        Guid organizationId,
        Guid customerId,
        string title,
        string description)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("Organization ID is required.");

        if (customerId == Guid.Empty)
            throw new DomainException("Customer ID is required.");

        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        OrganizationId = organizationId;
        CustomerId = customerId;

        Title = title.Trim();
        Description = description.Trim();

        Status = TicketStatus.Open;
        Priority = TicketPriority.Medium;
    }

    public void AssignAgent(Guid agentId)
    {
        if (agentId == Guid.Empty)
            throw new DomainException("Agent ID is required.");

        if (Status is TicketStatus.Closed or TicketStatus.Resolved)
            throw new DomainException(
                "Cannot assign a resolved or closed ticket.");

        AssignedAgentId = agentId;

        MarkUpdated();
    }

    public void ChangePriority(TicketPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new DomainException("Invalid ticket priority.");

        if (Status == TicketStatus.Closed)
            throw new DomainException("Ticket is closed.");

        Priority = priority;

        MarkUpdated();
    }

    public void ChangeStatus(TicketStatus newStatus)
    {
        if (Status == newStatus)
            return;

        if (!IsValidTransition(newStatus))
        {
            throw new DomainException(
                $"Cannot change ticket status from {Status} to {newStatus}."
            );
        }

        if (newStatus == TicketStatus.InProgress &&
            AssignedAgentId == null)
        {
            throw new DomainException(
                "Assign an agent before starting work."
            );
        }

        Status = newStatus;

        if (newStatus == TicketStatus.Resolved)
            ResolvedAt = DateTime.UtcNow;

        if (newStatus == TicketStatus.Closed)
            ClosedAt = DateTime.UtcNow;

        if (newStatus == TicketStatus.Reopened)
            ResolvedAt = null;

        MarkUpdated();
    }

    private bool IsValidTransition(TicketStatus newStatus)
    {
        return Status switch
        {
            TicketStatus.Open =>
                newStatus == TicketStatus.InProgress,

            TicketStatus.InProgress =>
                newStatus is TicketStatus.Pending
                    or TicketStatus.Resolved,

            TicketStatus.Pending =>
                newStatus == TicketStatus.InProgress,

            TicketStatus.Resolved =>
                newStatus is TicketStatus.Closed
                    or TicketStatus.Reopened,

            TicketStatus.Reopened =>
                newStatus == TicketStatus.InProgress,

            TicketStatus.Closed => false,

            _ => false
        };
    }
}