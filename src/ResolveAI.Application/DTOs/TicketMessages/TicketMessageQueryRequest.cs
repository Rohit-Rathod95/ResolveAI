using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.TicketMessages;

public class TicketMessageQueryRequest
{
    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}