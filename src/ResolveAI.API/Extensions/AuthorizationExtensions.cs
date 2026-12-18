namespace ResolveAI.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationPolicies(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));

            options.AddPolicy("AgentOnly", policy =>
                policy.RequireRole("Agent"));

            options.AddPolicy("CustomerOnly", policy =>
                policy.RequireRole("Customer"));

            options.AddPolicy("SupportStaff", policy =>
                policy.RequireRole("Admin", "Agent"));
        });

        return services;
    }
}