using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class KeepFeedbackReportHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_feedback_reports_interview_id",
                schema: "interviews",
                table: "feedback_reports");

            migrationBuilder.AddColumn<Guid>(
                name: "requested_by_user_id",
                schema: "interviews",
                table: "feedback_reports",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_feedback_reports_interview_id",
                schema: "interviews",
                table: "feedback_reports",
                column: "interview_id",
                unique: true,
                filter: "status = 1");

            migrationBuilder.CreateIndex(
                name: "ix_feedback_reports_interview_id_requested_on_utc",
                schema: "interviews",
                table: "feedback_reports",
                columns: new[] { "interview_id", "requested_on_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_feedback_reports_interview_id",
                schema: "interviews",
                table: "feedback_reports");

            migrationBuilder.DropIndex(
                name: "ix_feedback_reports_interview_id_requested_on_utc",
                schema: "interviews",
                table: "feedback_reports");

            migrationBuilder.DropColumn(
                name: "requested_by_user_id",
                schema: "interviews",
                table: "feedback_reports");

            migrationBuilder.CreateIndex(
                name: "ix_feedback_reports_interview_id",
                schema: "interviews",
                table: "feedback_reports",
                column: "interview_id",
                unique: true);
        }
    }
}
