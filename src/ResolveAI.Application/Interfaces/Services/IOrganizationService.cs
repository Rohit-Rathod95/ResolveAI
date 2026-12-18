using ResolveAI.Application.DTOs.Organizations;

namespace ResolveAI.Application.Interfaces.Services;

public interface IOrganizationService
{
    Task<OrganizationResponse> CreateAsync(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default);

    Task<OrganizationResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}