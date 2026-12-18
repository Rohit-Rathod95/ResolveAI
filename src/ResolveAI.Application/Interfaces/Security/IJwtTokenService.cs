using ResolveAI.Domain.Entities;

namespace ResolveAI.Application.Interfaces.Security;

public interface IJwtTokenService
{
    string GenerateToken(
        User user,
        OrganizationMembership membership);
}