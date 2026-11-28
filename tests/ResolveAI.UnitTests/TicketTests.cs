
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;
using Xunit;

namespace ResolveAI.UnitTests;

public class TicketTests
{
    private static Ticket CreateTicket()
    {
        return new Ticket(
            ticketNumber: "RA-1001",
            title: "VPN connection failed",
            description: "Unable to connect to office VPN.",
            priority: TicketPriority.High,
            createdById: Guid.NewGuid()
        );
    }

    [Fact]
    public void CreateTicket_ShouldHaveOpenStatus()
    {
        // Arrange & Act
        var ticket = CreateTicket();

        // Assert
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }

    [Fact]
    public void AssignTo_ShouldChangeStatusToAssigned()
    {
        var ticket = CreateTicket();
        var engineerId = Guid.NewGuid();

        ticket.AssignTo(engineerId);

        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Equal(engineerId, ticket.AssignedToId);
    }

    [Fact]
    public void StartProgress_ShouldChangeStatusToInProgress()
    {
        var ticket = CreateTicket();

        ticket.AssignTo(Guid.NewGuid());
        ticket.StartProgress();

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Resolve_ShouldSetResolvedStatusAndTimestamp()
    {
        var ticket = CreateTicket();

        ticket.AssignTo(Guid.NewGuid());
        ticket.StartProgress();

        ticket.Resolve();

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.NotNull(ticket.ResolvedAt);
    }

    [Fact]
    public void Resolve_WhenTicketIsOpen_ShouldThrowException()
    {
        var ticket = CreateTicket();

        Assert.Throws<InvalidOperationException>(
            () => ticket.Resolve()
        );
    }

    [Fact]
    public void Close_WhenTicketIsNotResolved_ShouldThrowException()
    {
        var ticket = CreateTicket();

        ticket.AssignTo(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(
            () => ticket.Close()
        );
    }
}
