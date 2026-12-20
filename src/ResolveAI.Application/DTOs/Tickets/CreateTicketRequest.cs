using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.Tickets;

public class CreateTicketRequest
{
    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
}