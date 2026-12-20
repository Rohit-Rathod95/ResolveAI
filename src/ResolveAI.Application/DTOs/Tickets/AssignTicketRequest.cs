using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.Tickets;

public class AssignTicketRequest
{
    [Required]
    public Guid? AgentId { get; set; }
}