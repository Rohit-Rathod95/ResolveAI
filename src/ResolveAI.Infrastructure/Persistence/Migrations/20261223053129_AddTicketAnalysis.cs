using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResolveAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketAnalysis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Tickets_Id_OrganizationId",
                table: "Tickets",
                columns: new[] { "Id", "OrganizationId" });

            migrationBuilder.CreateTable(
                name: "TicketAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    RecommendedPriority = table.Column<int>(type: "int", nullable: false),
                    Sentiment = table.Column<int>(type: "int", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RecommendedAction = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PromptVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketAnalyses", x => x.Id);
                    table.CheckConstraint("CK_TicketAnalyses_ConfidenceScore", "[ConfidenceScore] >= 0 AND [ConfidenceScore] <= 1");
                    table.ForeignKey(
                        name: "FK_TicketAnalyses_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketAnalyses_Tickets_TicketId_OrganizationId",
                        columns: x => new { x.TicketId, x.OrganizationId },
                        principalTable: "Tickets",
                        principalColumns: new[] { "Id", "OrganizationId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketAnalyses_Users_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketAnalyses_OrganizationId_ReviewStatus",
                table: "TicketAnalyses",
                columns: new[] { "OrganizationId", "ReviewStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketAnalyses_OrganizationId_TicketId_CreatedAt",
                table: "TicketAnalyses",
                columns: new[] { "OrganizationId", "TicketId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketAnalyses_ReviewedByUserId",
                table: "TicketAnalyses",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketAnalyses_TicketId_OrganizationId",
                table: "TicketAnalyses",
                columns: new[] { "TicketId", "OrganizationId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketAnalyses");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Tickets_Id_OrganizationId",
                table: "Tickets");
        }
    }
}
