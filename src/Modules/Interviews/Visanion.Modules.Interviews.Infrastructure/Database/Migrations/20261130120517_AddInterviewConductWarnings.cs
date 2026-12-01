using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddInterviewConductWarnings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "terminated_for",
                schema: "interviews",
                table: "interviews",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "warning",
                schema: "interviews",
                table: "interview_turns",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "terminated_for",
                schema: "interviews",
                table: "interviews");

            migrationBuilder.DropColumn(
                name: "warning",
                schema: "interviews",
                table: "interview_turns");
        }
    }
}
