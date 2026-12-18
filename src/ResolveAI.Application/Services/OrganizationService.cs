using ResolveAI.Application.DTOs.Organizations;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;

namespace ResolveAI.Application.Services;

public class OrganizationService : IOrganizationService
{
    private readonly IOrganizationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public OrganizationService(
        IOrganizationRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrganizationResponse> CreateAsync(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var organization = new Organization(request.Name);

        await _repository.AddAsync(
            organization,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToResponse(organization);
    }

    public async Task<OrganizationResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var organization = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return organization is null
            ? null
            : MapToResponse(organization);
    }

    private static OrganizationResponse MapToResponse(
        Organization organization)
    {
        return new OrganizationResponse
        {
            Id = organization.Id,
            Name = organization.Name,
            Status = organization.Status.ToString(),
            CreatedAt = organization.CreatedAt,
            UpdatedAt = organization.UpdatedAt
        };
    }
}