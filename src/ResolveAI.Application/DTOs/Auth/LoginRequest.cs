using System.ComponentModel.DataAnnotations;

namespace ResolveAI.Application.DTOs.Auth;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    public Guid OrganizationId { get; set; }
}