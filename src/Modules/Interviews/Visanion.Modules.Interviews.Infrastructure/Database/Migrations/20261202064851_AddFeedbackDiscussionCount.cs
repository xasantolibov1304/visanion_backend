using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddFeedbackDiscussionCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "feedback_discussions_started",
                schema: "interviews",
                table: "interviews",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "feedback_discussions_started",
                schema: "interviews",
                table: "interviews");
        }
    }
}
