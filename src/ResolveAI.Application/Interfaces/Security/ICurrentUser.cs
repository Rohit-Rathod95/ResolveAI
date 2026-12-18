namespace ResolveAI.Application.Interfaces.Security;

public interface ICurrentUser
{
    Guid UserId { get; }

    Guid OrganizationId { get; }

    string Role { get; }

    bool IsAuthenticated { get; }
}