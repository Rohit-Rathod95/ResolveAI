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

    Task<OrganizationMembership?> GetByIdAsync(
        Guid organizationId,
        Guid membershipId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationMembership>> GetByOrganizationIdAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<int> CountActiveAdminsAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<bool> IsActiveAdminAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsActiveAgentAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsActiveCustomerAsync(
    Guid organizationId,
    Guid userId,
    CancellationToken cancellationToken = default);
}