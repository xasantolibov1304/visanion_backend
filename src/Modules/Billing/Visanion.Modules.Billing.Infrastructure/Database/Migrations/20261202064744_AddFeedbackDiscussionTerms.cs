using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Billing.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddFeedbackDiscussionTerms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "trial_feedback_discussion_minutes",
                schema: "billing",
                table: "usage_limits",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "trial_feedback_discussions_per_interview",
                schema: "billing",
                table: "usage_limits",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "feedback_discussion_minutes",
                schema: "billing",
                table: "packages",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "feedback_discussions_per_interview",
                schema: "billing",
                table: "packages",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "feedback_discussion_minutes",
                schema: "billing",
                table: "entitlements",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "feedback_discussions_per_interview",
                schema: "billing",
                table: "entitlements",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                schema: "billing",
                table: "usage_limits",
                keyColumn: "id",
                keyValue: new Guid("6f1c2a4e-9b3d-4c57-8e21-0a5d7b9c3e14"),
                columns: new[] { "trial_feedback_discussion_minutes", "trial_feedback_discussions_per_interview" },
                values: new object[] { 5, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "trial_feedback_discussion_minutes",
                schema: "billing",
                table: "usage_limits");

            migrationBuilder.DropColumn(
                name: "trial_feedback_discussions_per_interview",
                schema: "billing",
                table: "usage_limits");

            migrationBuilder.DropColumn(
                name: "feedback_discussion_minutes",
                schema: "billing",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "feedback_discussions_per_interview",
                schema: "billing",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "feedback_discussion_minutes",
                schema: "billing",
                table: "entitlements");

            migrationBuilder.DropColumn(
                name: "feedback_discussions_per_interview",
                schema: "billing",
                table: "entitlements");
        }
    }
}
