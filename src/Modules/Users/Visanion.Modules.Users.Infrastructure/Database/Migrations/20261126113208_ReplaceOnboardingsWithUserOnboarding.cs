using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Users.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceOnboardingsWithUserOnboarding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "onboarding_answers",
                schema: "users");

            migrationBuilder.DropTable(
                name: "onboardings",
                schema: "users");

            migrationBuilder.CreateTable(
                name: "user_onboardings",
                schema: "users",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ds160_status = table.Column<int>(type: "integer", nullable: false),
                    interview_booking = table.Column<int>(type: "integer", nullable: true),
                    interview_date = table.Column<DateOnly>(type: "date", nullable: true),
                    ready_documents = table.Column<int[]>(type: "integer[]", nullable: false),
                    previous_visa_outcome = table.Column<int>(type: "integer", nullable: false),
                    refusal_count = table.Column<int>(type: "integer", nullable: true),
                    last_refused_on = table.Column<DateOnly>(type: "date", nullable: true),
                    english_level = table.Column<int>(type: "integer", nullable: false),
                    concerns = table.Column<int[]>(type: "integer[]", nullable: false),
                    completed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_onboardings", x => x.user_id);
                    table.ForeignKey(
                        name: "fk_user_onboardings_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_user_onboardings_visa_type_id",
                schema: "users",
                table: "user_onboardings",
                column: "visa_type_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_onboardings",
                schema: "users");

            migrationBuilder.CreateTable(
                name: "onboardings",
                schema: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_onboardings", x => x.id);
                    table.ForeignKey(
                        name: "fk_onboardings_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "onboarding_answers",
                schema: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    onboarding_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_onboarding_answers", x => x.id);
                    table.ForeignKey(
                        name: "fk_onboarding_answers_onboardings_onboarding_id",
                        column: x => x.onboarding_id,
                        principalSchema: "users",
                        principalTable: "onboardings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_onboarding_answers_onboarding_id_question_key",
                schema: "users",
                table: "onboarding_answers",
                columns: new[] { "onboarding_id", "question_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onboardings_user_id_visa_type_id",
                schema: "users",
                table: "onboardings",
                columns: new[] { "user_id", "visa_type_id" },
                unique: true);
        }
    }
}
