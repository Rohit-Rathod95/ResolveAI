using ResolveAI.Application.Interfaces.Security;

namespace ResolveAI.API.Services;

public class CurrentUserService : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?
            .User.Identity?.IsAuthenticated ?? false;

    public Guid UserId => GetGuidClaim("sub");

    public Guid OrganizationId =>
        GetGuidClaim("organization_id");

    public string Role =>
        _httpContextAccessor.HttpContext?
            .User.FindFirst("role")?.Value
        ?? throw new UnauthorizedAccessException(
            "Role claim is missing.");

    private Guid GetGuidClaim(string claimType)
    {
        var value = _httpContextAccessor.HttpContext?
            .User.FindFirst(claimType)?.Value;

        if (!Guid.TryParse(value, out var id) ||
            id == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                $"Invalid {claimType} claim.");
        }

        return id;
    }
}