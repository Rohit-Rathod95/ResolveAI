using Serilog;
using Serilog.Context;

namespace ResolveAI.API.Middleware;

public sealed class RequestContextMiddleware
{
    private readonly RequestDelegate _next;

    public RequestContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IDiagnosticContext diagnosticContext)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        var userId = context.User
            .FindFirst("sub")?.Value;

        var organizationId = context.User
            .FindFirst("organization_id")?.Value;

        var role = context.User
            .FindFirst("role")?.Value;

        diagnosticContext.Set("UserId", userId);
        diagnosticContext.Set("OrganizationId", organizationId);
        diagnosticContext.Set("Role", role);

        using (LogContext.PushProperty("UserId", userId))
        using (LogContext.PushProperty(
            "OrganizationId", organizationId))
        using (LogContext.PushProperty("Role", role))
        {
            await _next(context);
        }
    }
}