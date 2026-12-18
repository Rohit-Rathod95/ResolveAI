using ResolveAI.Domain.Entities;

namespace ResolveAI.Application.Interfaces.Repositories;

public interface IOrganizationMembershipRepository
{
    Task<OrganizationMembership?> GetAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationMembership>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        OrganizationMembership membership,
        CancellationToken cancellationToken = default);
}