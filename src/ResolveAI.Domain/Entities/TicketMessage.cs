using ResolveAI.Domain.Common;
using ResolveAI.Domain.Exceptions;

namespace ResolveAI.Domain.Entities;

public class TicketMessage : BaseEntity
{
    public Guid TicketId { get; private set; }

    public Guid SenderId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public bool IsInternal { get; private set; }

    public Ticket Ticket { get; private set; } = null!;

    public User Sender { get; private set; } = null!;

    private TicketMessage() { }

    public TicketMessage(
        Guid ticketId,
        Guid senderId,
        string content,
        bool isInternal = false)
    {
        if (ticketId == Guid.Empty)
            throw new DomainException("Ticket ID is required.");

        if (senderId == Guid.Empty)
            throw new DomainException("Sender ID is required.");

        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        TicketId = ticketId;
        SenderId = senderId;
        Content = content.Trim();
        IsInternal = isInternal;
    }
}