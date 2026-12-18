using Microsoft.EntityFrameworkCore;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Entities;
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
                m => m.OrganizationId == organizationId
                  && m.UserId == userId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<OrganizationMembership>>
        GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationMemberships
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Include(m => m.Organization)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        OrganizationMembership membership,
        CancellationToken cancellationToken = default)
    {
        await _context.OrganizationMemberships.AddAsync(
            membership,
            cancellationToken);
    }
}