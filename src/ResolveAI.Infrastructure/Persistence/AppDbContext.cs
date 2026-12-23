using Microsoft.EntityFrameworkCore;
using ResolveAI.Domain.Entities;

namespace ResolveAI.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Organization> Organizations
        => Set<Organization>();

    public DbSet<OrganizationMembership> OrganizationMemberships
        => Set<OrganizationMembership>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketMessage> TicketMessages
        => Set<TicketMessage>();

    public DbSet<TicketAnalysis> TicketAnalyses
    => Set<TicketAnalysis>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}