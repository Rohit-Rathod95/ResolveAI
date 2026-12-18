using ResolveAI.Application.DTOs.Auth;

namespace ResolveAI.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterOrganizationAsync(
        RegisterOrganizationRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}