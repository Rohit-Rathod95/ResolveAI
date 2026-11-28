
using ResolveAI.Domain.Enums;

namespace ResolveAI.Domain.Entities;

public class Ticket : BaseEntity
{
    public string TicketNumber { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public TicketStatus Status { get; private set; }

    public TicketPriority Priority { get; private set; }

    public Guid CreatedById { get; private set; }

    public Guid? AssignedToId { get; private set; }

    public DateTime? ResolvedAt { get; private set; }

    private Ticket() { }

    public Ticket(
        string ticketNumber,
        string title,
        string description,
        TicketPriority priority,
        Guid createdById)
    {
        if (string.IsNullOrWhiteSpace(ticketNumber))
            throw new ArgumentException("Ticket number is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Ticket title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Ticket description is required.");

        if (createdById == Guid.Empty)
            throw new ArgumentException("Creator ID is required.");

        TicketNumber = ticketNumber;
        Title = title.Trim();
        Description = description.Trim();
        Priority = priority;
        CreatedById = createdById;
        Status = TicketStatus.Open;
    }

    public void AssignTo(Guid engineerId)
    {
        if (engineerId == Guid.Empty)
            throw new ArgumentException("Engineer ID is required.");

        if (Status == TicketStatus.Resolved ||
            Status == TicketStatus.Closed)
            throw new InvalidOperationException(
                "Cannot assign a completed ticket.");

        AssignedToId = engineerId;
        Status = TicketStatus.Assigned;

        UpdateTimestamp();
    }

    public void StartProgress()
    {
        if (Status != TicketStatus.Assigned)
            throw new InvalidOperationException(
                "Only assigned tickets can be started.");

        Status = TicketStatus.InProgress;
        UpdateTimestamp();
    }

    public void Resolve()
    {
        if (Status != TicketStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress tickets can be resolved.");

        Status = TicketStatus.Resolved;
        ResolvedAt = DateTime.UtcNow;

        UpdateTimestamp();
    }

    public void Close()
    {
        if (Status != TicketStatus.Resolved)
            throw new InvalidOperationException(
                "Only resolved tickets can be closed.");

        Status = TicketStatus.Closed;
        UpdateTimestamp();
    }

    public void ChangePriority(TicketPriority priority)
    {
        if (Status == TicketStatus.Closed)
            throw new InvalidOperationException(
                "Cannot change priority of a closed ticket.");

        Priority = priority;
        UpdateTimestamp();
    }
}
