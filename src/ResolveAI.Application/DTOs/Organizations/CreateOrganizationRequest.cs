using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.Organizations;

public class CreateOrganizationRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}