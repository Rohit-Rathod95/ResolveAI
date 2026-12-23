using Microsoft.Extensions.DependencyInjection;
using ResolveAI.Application.Interfaces.Services;
using ResolveAI.Application.Services;

namespace ResolveAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            IOrganizationService,
            OrganizationService>();


        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IMemberService, MemberService>();

        services.AddScoped<ITicketService, TicketService>();
        
        services.AddScoped<
    ITicketMessageService,
    TicketMessageService>();

    services.AddScoped<
    ITicketAnalysisService,
    TicketAnalysisService>();
        
        return services;
    }
}