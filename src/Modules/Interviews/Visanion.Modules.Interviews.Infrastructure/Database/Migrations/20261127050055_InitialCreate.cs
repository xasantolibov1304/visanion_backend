using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "interviews");

            migrationBuilder.CreateTable(
                name: "interviews",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_code = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: false),
                    visa_type_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    language = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    difficulty = table.Column<int>(type: "integer", nullable: false),
                    interviewer = table.Column<int>(type: "integer", nullable: false),
                    prompt_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    max_turns = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    started_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    finished_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interviews", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    content = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    error = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "interview_turns",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_id = table.Column<Guid>(type: "uuid", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    question = table.Column<string>(type: "text", nullable: true),
                    answer = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    opened_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    asked_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    answered_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interview_turns", x => x.id);
                    table.ForeignKey(
                        name: "fk_interview_turns_interviews_interview_id",
                        column: x => x.interview_id,
                        principalSchema: "interviews",
                        principalTable: "interviews",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_interview_turns_interview_id_number",
                schema: "interviews",
                table: "interview_turns",
                columns: new[] { "interview_id", "number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_interviews_user_id_started_on_utc",
                schema: "interviews",
                table: "interviews",
                columns: new[] { "user_id", "started_on_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_occurred_on_utc",
                schema: "interviews",
                table: "outbox_messages",
                column: "occurred_on_utc",
                filter: "processed_on_utc IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "interview_turns",
                schema: "interviews");

            migrationBuilder.DropTable(
                name: "outbox_messages",
                schema: "interviews");

            migrationBuilder.DropTable(
                name: "interviews",
                schema: "interviews");
        }
    }
}
