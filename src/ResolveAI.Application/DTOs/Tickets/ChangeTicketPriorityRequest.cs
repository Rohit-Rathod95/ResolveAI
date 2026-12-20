using System.ComponentModel.DataAnnotations;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.DTOs.Tickets;

public class ChangeTicketPriorityRequest
{
    [Required]
    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority? Priority { get; set; }
}