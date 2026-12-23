using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResolveAI.Domain.Entities;

namespace ResolveAI.Infrastructure.Persistence.Configurations;

public class TicketAnalysisConfiguration
    : IEntityTypeConfiguration<TicketAnalysis>
{
    public void Configure(
        EntityTypeBuilder<TicketAnalysis> builder)
    {
        builder.ToTable("TicketAnalyses", table =>
        {
            table.HasCheckConstraint(
                "CK_TicketAnalyses_ConfidenceScore",
                "[ConfidenceScore] >= 0 AND [ConfidenceScore] <= 1");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Category)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.RecommendedPriority)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.Sentiment)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.ReviewStatus)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.Summary)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(a => a.RecommendedAction)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(a => a.ConfidenceScore)
            .HasPrecision(5, 4)
            .IsRequired();

        builder.Property(a => a.Provider)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Model)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(a => a.PromptVersion)
            .HasMaxLength(50)
            .IsRequired();

        // Organization relationship
        builder.HasOne(a => a.Organization)
            .WithMany()
            .HasForeignKey(a => a.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Tenant-safe ticket relationship
        builder.HasOne(a => a.Ticket)
            .WithMany()
            .HasForeignKey(a => new
            {
                a.TicketId,
                a.OrganizationId
            })
            .HasPrincipalKey(t => new
            {
                t.Id,
                t.OrganizationId
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Human reviewer relationship
        builder.HasOne(a => a.ReviewedByUser)
            .WithMany()
            .HasForeignKey(a => a.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // SQL Server optimistic concurrency protection
        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        // Analysis history queries
        builder.HasIndex(a => new
        {
            a.OrganizationId,
            a.TicketId,
            a.CreatedAt
        });

        // Pending review queries
        builder.HasIndex(a => new
        {
            a.OrganizationId,
            a.ReviewStatus
        });
    }
}