using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddFeedbackReportsAndVoiceMode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "feedback_language",
                schema: "interviews",
                table: "interviews",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "mode",
                schema: "interviews",
                table: "interviews",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "feedback_reports",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    language = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    prompt_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    overall_score = table.Column<int>(type: "integer", nullable: true),
                    risk_level = table.Column<int>(type: "integer", nullable: true),
                    summary = table.Column<string>(type: "text", nullable: true),
                    failure_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    requested_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_feedback_reports", x => x.id);
                    table.ForeignKey(
                        name: "fk_feedback_reports_interviews_interview_id",
                        column: x => x.interview_id,
                        principalSchema: "interviews",
                        principalTable: "interviews",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "answer_reviews",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    feedback_report_id = table.Column<Guid>(type: "uuid", nullable: false),
                    turn_number = table.Column<int>(type: "integer", nullable: false),
                    assessment = table.Column<string>(type: "text", nullable: false),
                    better_answer = table.Column<string>(type: "text", nullable: true),
                    is_flagged = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_answer_reviews", x => x.id);
                    table.ForeignKey(
                        name: "fk_answer_reviews_feedback_reports_feedback_report_id",
                        column: x => x.feedback_report_id,
                        principalSchema: "interviews",
                        principalTable: "feedback_reports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "feedback_criteria",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    feedback_report_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criterion = table.Column<int>(type: "integer", nullable: false),
                    score = table.Column<int>(type: "integer", nullable: false),
                    comment = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_feedback_criteria", x => x.id);
                    table.ForeignKey(
                        name: "fk_feedback_criteria_feedback_reports_feedback_report_id",
                        column: x => x.feedback_report_id,
                        principalSchema: "interviews",
                        principalTable: "feedback_reports",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_answer_reviews_feedback_report_id_turn_number",
                schema: "interviews",
                table: "answer_reviews",
                columns: new[] { "feedback_report_id", "turn_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_feedback_criteria_feedback_report_id_criterion",
                schema: "interviews",
                table: "feedback_criteria",
                columns: new[] { "feedback_report_id", "criterion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_feedback_reports_interview_id",
                schema: "interviews",
                table: "feedback_reports",
                column: "interview_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_feedback_reports_user_id",
                schema: "interviews",
                table: "feedback_reports",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "answer_reviews",
                schema: "interviews");

            migrationBuilder.DropTable(
                name: "feedback_criteria",
                schema: "interviews");

            migrationBuilder.DropTable(
                name: "feedback_reports",
                schema: "interviews");

            migrationBuilder.DropColumn(
                name: "feedback_language",
                schema: "interviews",
                table: "interviews");

            migrationBuilder.DropColumn(
                name: "mode",
                schema: "interviews",
                table: "interviews");
        }
    }
}
