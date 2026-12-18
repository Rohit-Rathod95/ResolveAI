using ResolveAI.Application.DTOs.Members;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.Services;

public class MemberService : IMemberService
{
    private readonly IUserRepository _users;
    private readonly IOrganizationMembershipRepository _memberships;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(
        IUserRepository users,
        IOrganizationMembershipRepository memberships,
        IPasswordHasher passwordHasher,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _memberships = memberships;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    private void EnsureAdmin()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.Role != UserRole.Admin.ToString())
        {
            throw new ForbiddenException(
                "Administrator access is required.");
        }
    }

    public async Task<MemberResponse> CreateAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var organizationId = _currentUser.OrganizationId;

        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        if (request.Role is not UserRole role ||
            !Enum.IsDefined(role))
        {
            throw new ArgumentException("Invalid member role.");
        }

        if (await _users.ExistsByEmailAsync(
            email, cancellationToken))
        {
            throw new ConflictException(
                "A user with this email already exists.");
        }

        var passwordHash = _passwordHasher.Hash(
            request.Password);

        var user = new User(
            request.FullName,
            email,
            passwordHash);

        var membership = new OrganizationMembership(
            organizationId,
            user.Id,
            role);

        await _users.AddAsync(user, cancellationToken);

        await _memberships.AddAsync(
            membership, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToResponse(membership, user);
    }

    public async Task<IReadOnlyList<MemberResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var memberships =
            await _memberships.GetByOrganizationIdAsync(
                _currentUser.OrganizationId,
                cancellationToken);

        return memberships
            .Select(m => MapToResponse(m, m.User))
            .ToList();
    }

    public async Task<MemberResponse?> GetByIdAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var membership = await _memberships.GetByIdAsync(
            _currentUser.OrganizationId,
            membershipId,
            cancellationToken);

        if (membership is null)
        {
            return null;
        }

        return MapToResponse(membership, membership.User);
    }

    private static MemberResponse MapToResponse(
        OrganizationMembership membership,
        User user)
    {
        return new MemberResponse
        {
            MembershipId = membership.Id,
            UserId = user.Id,
            OrganizationId = membership.OrganizationId,
            FullName = user.FullName,
            Email = user.Email,
            Role = membership.Role.ToString(),
            IsActive = membership.IsActive,
            IsUserActive = user.IsActive,
            JoinedAt = membership.CreatedAt,
            UpdatedAt = membership.UpdatedAt
        };
    }

    private async Task<OrganizationMembership> GetRequiredMemberAsync(
    Guid membershipId,
    CancellationToken cancellationToken)
{
    var membership = await _memberships.GetByIdAsync(
        _currentUser.OrganizationId,
        membershipId,
        cancellationToken);

    if (membership is null)
    {
        throw new NotFoundException("Member not found.");
    }

    return membership;
}
private void EnsureNotSelf(
    OrganizationMembership membership)
{
    if (membership.UserId == _currentUser.UserId)
    {
        throw new ForbiddenException(
            "You cannot modify your own role or deactivate yourself.");
    }
}

private async Task EnsureNotLastAdminAsync(
    OrganizationMembership membership,
    CancellationToken cancellationToken)
{
    if (membership.Role != UserRole.Admin ||
        !membership.IsActive ||
        !membership.User.IsActive)
    {
        return;
    }

    var adminCount =
        await _memberships.CountActiveAdminsAsync(
            _currentUser.OrganizationId,
            cancellationToken);

    if (adminCount <= 1)
    {
        throw new ConflictException(
            "The organization must have at least one active administrator.");
    }
}
private async Task EnsureActiveAdminAsync(
    CancellationToken cancellationToken)
{
    EnsureAdmin();

    var user = await _users.GetByIdAsync(
        _currentUser.UserId,
        cancellationToken);

    var membership = await _memberships.GetAsync(
        _currentUser.OrganizationId,
        _currentUser.UserId,
        cancellationToken);

    if (user is null ||
        !user.IsActive ||
        membership is null ||
        !membership.IsActive ||
        membership.Role != UserRole.Admin)
    {
        throw new ForbiddenException(
            "Active administrator access is required.");
    }
}
public async Task<MemberResponse> ChangeRoleAsync(
    Guid membershipId,
    ChangeMemberRoleRequest request,
    CancellationToken cancellationToken = default)
{
    EnsureAdmin();

    if (request.Role is not UserRole newRole ||
        !Enum.IsDefined(newRole))
    {
        throw new ArgumentException("Invalid member role.");
    }

    MemberResponse? response = null;

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveAdminAsync(ct);

            var membership =
                await GetRequiredMemberAsync(membershipId, ct);

            if (membership.Role == newRole)
            {
                response = MapToResponse(
                    membership, membership.User);

                return;
            }

            EnsureNotSelf(membership);

            if (membership.Role == UserRole.Admin &&
                newRole != UserRole.Admin)
            {
                await EnsureNotLastAdminAsync(membership, ct);
            }

            membership.ChangeRole(newRole);

            await _unitOfWork.SaveChangesAsync(ct);

            response = MapToResponse(
                membership, membership.User);
        },
        cancellationToken);

    return response!;
}

public async Task DeactivateAsync(
    Guid membershipId,
    CancellationToken cancellationToken = default)
{
    EnsureAdmin();

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveAdminAsync(ct);

            var membership =
                await GetRequiredMemberAsync(membershipId, ct);

            EnsureNotSelf(membership);

            if (!membership.IsActive)
            {
                return;
            }

            await EnsureNotLastAdminAsync(membership, ct);

            membership.Deactivate();

            await _unitOfWork.SaveChangesAsync(ct);
        },
        cancellationToken);
}
public async Task ActivateAsync(
    Guid membershipId,
    CancellationToken cancellationToken = default)
{
    EnsureAdmin();

    await _unitOfWork.ExecuteInTransactionAsync(
        async ct =>
        {
            await EnsureActiveAdminAsync(ct);

            var membership =
                await GetRequiredMemberAsync(membershipId, ct);

            if (!membership.User.IsActive)
            {
                throw new ConflictException(
                    "The global user account is inactive.");
            }

            if (membership.IsActive)
            {
                return;
            }

            membership.Activate();

            await _unitOfWork.SaveChangesAsync(ct);
        },
        cancellationToken);
}

}