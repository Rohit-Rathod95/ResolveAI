using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ResolveAI.Infrastructure.Persistence;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Infrastructure.Repositories;
using ResolveAI.Application.Interfaces;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.Infrastructure.Security;


namespace ResolveAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing."
            );

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<
                            IOrganizationRepository,
                            OrganizationRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IUserRepository, UserRepository>();

services.AddScoped<
    IOrganizationMembershipRepository,
    OrganizationMembershipRepository>();


    services.AddOptions<JwtSettings>()
    .Bind(configuration.GetSection(JwtSettings.SectionName))
    .Validate(settings =>
        !string.IsNullOrWhiteSpace(settings.Issuer) &&
        !string.IsNullOrWhiteSpace(settings.Audience) &&
        System.Text.Encoding.UTF8.GetByteCount(
            settings.SecretKey) >= 32 &&
        settings.ExpirationMinutes > 0,
        "Invalid JWT configuration.")
    .ValidateOnStart();

services.AddScoped<
    IPasswordHasher,
    PasswordHasherService>();

services.AddScoped<
    IJwtTokenService,
    JwtTokenService>();

services.AddScoped<ITicketRepository, TicketRepository>();

services.AddScoped<
    ITicketMessageRepository,
    TicketMessageRepository>();

        return services;
    }
}