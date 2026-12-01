using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Billing.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddUsageLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "usage_limits",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trial_interviews = table.Column<int>(type: "integer", nullable: false),
                    trial_document_uploads = table.Column<int>(type: "integer", nullable: false),
                    trial_document_checks = table.Column<int>(type: "integer", nullable: false),
                    document_uploads_per_day = table.Column<int>(type: "integer", nullable: false),
                    document_checks_per_day = table.Column<int>(type: "integer", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usage_limits", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "billing",
                table: "usage_limits",
                columns: new[] { "id", "document_checks_per_day", "document_uploads_per_day", "trial_document_checks", "trial_document_uploads", "trial_interviews", "updated_on_utc" },
                values: new object[] { new Guid("6f1c2a4e-9b3d-4c57-8e21-0a5d7b9c3e14"), 3, 10, 1, 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usage_limits",
                schema: "billing");
        }
    }
}
