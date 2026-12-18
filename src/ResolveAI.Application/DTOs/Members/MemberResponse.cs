namespace ResolveAI.Application.DTOs.Members;

public class MemberResponse
{
    public Guid MembershipId { get; set; }

    public Guid UserId { get; set; }

    public Guid OrganizationId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsUserActive { get; set; }

    public DateTime JoinedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}