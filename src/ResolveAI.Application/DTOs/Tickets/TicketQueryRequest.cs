using System.ComponentModel.DataAnnotations;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.DTOs.Tickets;

public class TicketQueryRequest
{
    [StringLength(200)]
    public string? Search { get; set; }

    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; set; }

    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority? Priority { get; set; }

    public Guid? AssignedAgentId { get; set; }

    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    [RegularExpression("^(asc|desc)$")]
    public string SortOrder { get; set; } = "desc";
}