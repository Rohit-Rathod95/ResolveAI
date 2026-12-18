using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ResolveAI.Infrastructure.Persistence;
using ResolveAI.Application.Interfaces.Repositories;
using ResolveAI.Infrastructure.Repositories;
using ResolveAI.Application.Interfaces;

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

        return services;
    }
}