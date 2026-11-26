using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Catalog.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "catalog");

            migrationBuilder.CreateTable(
                name: "countries",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_countries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country_translations",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_country_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_country_translations_countries_country_id",
                        column: x => x.country_id,
                        principalSchema: "catalog",
                        principalTable: "countries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "visa_types",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    country_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_visa_types", x => x.id);
                    table.ForeignKey(
                        name: "fk_visa_types_countries_country_id",
                        column: x => x.country_id,
                        principalSchema: "catalog",
                        principalTable: "countries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prompt_versions",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose = table.Column<int>(type: "integer", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    text = table.Column<string>(type: "character varying(50000)", maxLength: 50000, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    activated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    retired_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prompt_versions", x => x.id);
                    table.ForeignKey(
                        name: "fk_prompt_versions_visa_types_visa_type_id",
                        column: x => x.visa_type_id,
                        principalSchema: "catalog",
                        principalTable: "visa_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "questions",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_questions_visa_types_visa_type_id",
                        column: x => x.visa_type_id,
                        principalSchema: "catalog",
                        principalTable: "visa_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "visa_type_translations",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    visa_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_visa_type_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_visa_type_translations_visa_types_visa_type_id",
                        column: x => x.visa_type_id,
                        principalSchema: "catalog",
                        principalTable: "visa_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "question_translations",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_question_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_question_translations_questions_question_id",
                        column: x => x.question_id,
                        principalSchema: "catalog",
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_countries_code",
                schema: "catalog",
                table: "countries",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_country_translations_country_id_locale",
                schema: "catalog",
                table: "country_translations",
                columns: new[] { "country_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prompt_versions_purpose_visa_type_id_status",
                schema: "catalog",
                table: "prompt_versions",
                columns: new[] { "purpose", "visa_type_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_prompt_versions_purpose_visa_type_id_version",
                schema: "catalog",
                table: "prompt_versions",
                columns: new[] { "purpose", "visa_type_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_prompt_versions_visa_type_id",
                schema: "catalog",
                table: "prompt_versions",
                column: "visa_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_question_translations_question_id_locale",
                schema: "catalog",
                table: "question_translations",
                columns: new[] { "question_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_questions_visa_type_id_sort_order",
                schema: "catalog",
                table: "questions",
                columns: new[] { "visa_type_id", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_visa_type_translations_visa_type_id_locale",
                schema: "catalog",
                table: "visa_type_translations",
                columns: new[] { "visa_type_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_visa_types_country_id_code",
                schema: "catalog",
                table: "visa_types",
                columns: new[] { "country_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "country_translations",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "prompt_versions",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "question_translations",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "visa_type_translations",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "questions",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "visa_types",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "countries",
                schema: "catalog");
        }
    }
}
