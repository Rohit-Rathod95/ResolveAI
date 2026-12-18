using ResolveAI.Application.DTOs.Auth;
using ResolveAI.Application.Exceptions;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IOrganizationRepository _organizations;
    private readonly IOrganizationMembershipRepository _memberships;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUserRepository users,
        IOrganizationRepository organizations,
        IOrganizationMembershipRepository memberships,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtService,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _organizations = organizations;
        _memberships = memberships;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponse> RegisterOrganizationAsync(
        RegisterOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(
            email, cancellationToken))
        {
            throw new ConflictException(
                "An account with this email already exists.");
        }

        var organization = new Organization(
            request.OrganizationName);

        var passwordHash = _passwordHasher.Hash(
            request.Password);

        var user = new User(
            request.FullName,
            email,
            passwordHash);

        var membership = new OrganizationMembership(
            organization.Id,
            user.Id,
            UserRole.Admin);

        await _organizations.AddAsync(
            organization, cancellationToken);

        await _users.AddAsync(
            user, cancellationToken);

        await _memberships.AddAsync(
            membership, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return CreateResponse(
            user,
            organization,
            membership);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null ||
            !_passwordHasher.Verify(
                user.PasswordHash, request.Password) ||
            !user.IsActive)
        {
            throw new AuthenticationException(
                "Invalid credentials or organization access.");
        }

        var organization = await _organizations.GetByIdAsync(
            request.OrganizationId,
            cancellationToken);

        if (organization is null ||
            organization.Status != OrganizationStatus.Active)
        {
            throw new AuthenticationException(
                "Invalid credentials or organization access.");
        }

        var membership = await _memberships.GetAsync(
            organization.Id,
            user.Id,
            cancellationToken);

        if (membership is null || !membership.IsActive)
        {
            throw new AuthenticationException(
                "Invalid credentials or organization access.");
        }

        return CreateResponse(
            user,
            organization,
            membership);
    }

    private AuthResponse CreateResponse(
        User user,
        Organization organization,
        OrganizationMembership membership)
    {
        return new AuthResponse
        {
            UserId = user.Id,
            OrganizationId = organization.Id,
            OrganizationName = organization.Name,
            FullName = user.FullName,
            Email = user.Email,
            Role = membership.Role.ToString(),
            AccessToken = _jwtService.GenerateToken(
                user, membership)
        };
    }
}