using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.TicketMessages;

public class CreateTicketMessageRequest
{
    [Required]
    [StringLength(10000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;
}