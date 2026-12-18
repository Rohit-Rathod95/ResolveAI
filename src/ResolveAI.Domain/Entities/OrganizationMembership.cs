using ResolveAI.Domain.Common;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Domain.Entities;

public class OrganizationMembership : BaseEntity
{
    public Guid OrganizationId { get; private set; }

    public Guid UserId { get; private set; }

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public Organization Organization { get; private set; } = null!;

    public User User { get; private set; } = null!;

    private OrganizationMembership() { }

    public OrganizationMembership(
        Guid organizationId,
        Guid userId,
        UserRole role)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Organization ID is required.",
                nameof(organizationId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "User ID is required.",
                nameof(userId));
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }

        OrganizationId = organizationId;
        UserId = userId;
        Role = role;
    }

    public void ChangeRole(UserRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }

        Role = role;

        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}