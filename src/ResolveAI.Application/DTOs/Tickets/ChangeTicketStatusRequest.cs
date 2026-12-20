using System.ComponentModel.DataAnnotations;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.DTOs.Tickets;

public class ChangeTicketStatusRequest
{
    [Required]
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; set; }
}