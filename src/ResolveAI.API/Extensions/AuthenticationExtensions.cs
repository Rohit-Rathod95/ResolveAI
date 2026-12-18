using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ResolveAI.Infrastructure.Security;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Domain.Enums;

namespace ResolveAI.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtSettings.SecretKey)),

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        NameClaimType = "sub",
                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.Zero
                    };

                    options.Events = new JwtBearerEvents
{
    OnTokenValidated = async context =>
    {
        var principal = context.Principal;

        if (!Guid.TryParse(
                principal?.FindFirst("sub")?.Value,
                out var userId) ||
            !Guid.TryParse(
                principal?.FindFirst("organization_id")?.Value,
                out var organizationId))
        {
            context.Fail("Invalid token claims.");
            return;
        }

        var services = context.HttpContext.RequestServices;

        var users =
            services.GetRequiredService<IUserRepository>();

        var organizations =
            services.GetRequiredService<IOrganizationRepository>();

        var memberships =
            services.GetRequiredService<
                IOrganizationMembershipRepository>();

        var ct = context.HttpContext.RequestAborted;

        var user = await users.GetByIdAsync(userId, ct);

        var organization = await organizations.GetByIdAsync(
            organizationId, ct);

        var membership = await memberships.GetAsync(
            organizationId, userId, ct);

        if (user is null || !user.IsActive ||
            organization is null ||
            organization.Status != OrganizationStatus.Active ||
            membership is null || !membership.IsActive ||
            membership.Role.ToString() !=
                principal?.FindFirst("role")?.Value)
        {
            context.Fail("Organization access is no longer valid.");
        }
    }
};
            });

        return services;
    }
}