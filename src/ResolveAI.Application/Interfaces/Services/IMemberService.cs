using ResolveAI.Application.DTOs.Members;

namespace ResolveAI.Application.Interfaces.Services;

public interface IMemberService
{
    Task<MemberResponse> CreateAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MemberResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<MemberResponse?> GetByIdAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default);

    Task<MemberResponse> ChangeRoleAsync(
        Guid membershipId,
        ChangeMemberRoleRequest request,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default);
}