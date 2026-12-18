using ResolveAI.Domain.Common;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public OrganizationStatus Status { get; private set; }

    private Organization() { }

    public Organization(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Organization name is required.",
                nameof(name)
            );
        }

        Name = name.Trim();
        Status = OrganizationStatus.Active;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Organization name is required.",
                nameof(name)
            );
        }

        Name = name.Trim();

        MarkUpdated();
    }

    public void Suspend()
    {
        Status = OrganizationStatus.Suspended;
        MarkUpdated();
    }

    public void Activate()
    {
        Status = OrganizationStatus.Active;
        MarkUpdated();
    }
}