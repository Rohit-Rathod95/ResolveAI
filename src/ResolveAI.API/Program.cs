using ResolveAI.Application;
using ResolveAI.Infrastructure;
using ResolveAI.API.Extensions;
using ResolveAI.API.Services;
using ResolveAI.Application.Interfaces.Security;
using ResolveAI.API.ExceptionHandlers;
using ResolveAI.API.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Structured logging
builder.Services.AddSerilog((services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

// Global exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Standardized error responses
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var httpContext = context.HttpContext;

        context.ProblemDetails.Instance ??=
            httpContext.Request.Path.Value;

        context.ProblemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        context.ProblemDetails.Extensions["correlationId"] =
            httpContext.Items[
                CorrelationIdMiddleware.ItemKey]?.ToString()
            ?? httpContext.TraceIdentifier;
    };
});

// API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Clean Architecture dependencies
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Authentication and authorization
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationPolicies();

// Current user context
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUser,
    CurrentUserService>();

var app = builder.Build();

// Request correlation
app.UseMiddleware<CorrelationIdMiddleware>();

// HTTP request logging
app.UseSerilogRequestLogging();

// Centralized exception handling
app.UseExceptionHandler();

// Handle empty HTTP error responses
app.UseStatusCodePages();

// Environment-specific configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// Authentication
app.UseAuthentication();

// Authenticated request context
app.UseMiddleware<RequestContextMiddleware>();

// Authorization
app.UseAuthorization();

// API endpoints
app.MapControllers();

app.Run();