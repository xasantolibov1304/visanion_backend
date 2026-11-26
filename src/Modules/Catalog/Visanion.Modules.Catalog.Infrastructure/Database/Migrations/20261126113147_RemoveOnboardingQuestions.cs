using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Catalog.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOnboardingQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "onboarding_question_translations",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "onboarding_questions",
                schema: "catalog");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "onboarding_questions",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    answer_type = table.Column<int>(type: "integer", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false),
                    key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_onboarding_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_onboarding_questions_visa_types_visa_type_id",
                        column: x => x.visa_type_id,
                        principalSchema: "catalog",
                        principalTable: "visa_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onboarding_question_translations",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    onboarding_question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_onboarding_question_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_onboarding_question_translations_onboarding_questions_onboa",
                        column: x => x.onboarding_question_id,
                        principalSchema: "catalog",
                        principalTable: "onboarding_questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_onboarding_question_translations_onboarding_question_id_loc",
                schema: "catalog",
                table: "onboarding_question_translations",
                columns: new[] { "onboarding_question_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_onboarding_questions_visa_type_id_key",
                schema: "catalog",
                table: "onboarding_questions",
                columns: new[] { "visa_type_id", "key" },
                unique: true);
        }
    }
}
