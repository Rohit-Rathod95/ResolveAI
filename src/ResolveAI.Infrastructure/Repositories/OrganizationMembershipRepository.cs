using Microsoft.EntityFrameworkCore;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;
using ResolveAI.Infrastructure.Persistence;

namespace ResolveAI.Infrastructure.Repositories;

public class OrganizationMembershipRepository
    : IOrganizationMembershipRepository
{
    private readonly AppDbContext _context;

    public OrganizationMembershipRepository(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrganizationMembership?> GetAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .FirstOrDefaultAsync(
                m => m.OrganizationId == organizationId &&
                     m.UserId == userId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<OrganizationMembership>>
        GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .AsNoTracking()
            .Include(m => m.Organization)
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        OrganizationMembership membership,
        CancellationToken cancellationToken = default)
    {
        await _context.OrganizationMemberships
            .AddAsync(membership, cancellationToken);
    }

    public async Task<OrganizationMembership?> GetByIdAsync(
        Guid organizationId,
        Guid membershipId,
        CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .Include(m => m.User)
            .FirstOrDefaultAsync(
                m => m.Id == membershipId &&
                     m.OrganizationId == organizationId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<OrganizationMembership>>
        GetByOrganizationIdAsync(
            Guid organizationId,
            CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .AsNoTracking()
            .Include(m => m.User)
            .Where(m => m.OrganizationId == organizationId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountActiveAdminsAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .CountAsync(
                m => m.OrganizationId == organizationId &&
                     m.Role == UserRole.Admin &&
                     m.IsActive &&
                     m.User.IsActive,
                cancellationToken);
    }

    public async Task<bool> IsActiveAdminAsync(
    Guid organizationId,
    Guid userId,
    CancellationToken cancellationToken = default)
{
    return await _context.OrganizationMemberships
        .AnyAsync(m =>
            m.OrganizationId == organizationId &&
            m.UserId == userId &&
            m.IsActive &&
            m.Role == UserRole.Admin &&
            m.User.IsActive &&
            m.Organization.Status == OrganizationStatus.Active,
            cancellationToken);
}


public async Task<bool> IsActiveAgentAsync(
    Guid organizationId,
    Guid userId,
    CancellationToken cancellationToken = default)
{
    return await _context.OrganizationMemberships
        .AnyAsync(m =>
            m.OrganizationId == organizationId &&
            m.UserId == userId &&
            m.Role == UserRole.Agent &&
            m.IsActive &&
            m.User.IsActive &&
            m.Organization.Status == OrganizationStatus.Active,
            cancellationToken);
}

public async Task<bool> IsActiveCustomerAsync(
    Guid organizationId,
    Guid userId,
    CancellationToken cancellationToken = default)
{
    return await _context.OrganizationMemberships
        .AnyAsync(m =>
            m.OrganizationId == organizationId &&
            m.UserId == userId &&
            m.Role == UserRole.Customer &&
            m.IsActive &&
            m.User.IsActive &&
            m.Organization.Status == OrganizationStatus.Active,
            cancellationToken);
}
}