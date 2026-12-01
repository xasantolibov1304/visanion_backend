using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Catalog.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "required_document_kinds",
                schema: "catalog",
                table: "visa_types",
                newName: "required_document_types");

            migrationBuilder.CreateTable(
                name: "document_types",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    category = table.Column<int>(type: "integer", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "document_type_translations",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_type_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_document_type_translations_document_types_document_type_id",
                        column: x => x.document_type_id,
                        principalSchema: "catalog",
                        principalTable: "document_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_document_type_translations_document_type_id_locale",
                schema: "catalog",
                table: "document_type_translations",
                columns: new[] { "document_type_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_document_types_code",
                schema: "catalog",
                table: "document_types",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_type_translations",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "document_types",
                schema: "catalog");

            migrationBuilder.RenameColumn(
                name: "required_document_types",
                schema: "catalog",
                table: "visa_types",
                newName: "required_document_kinds");
        }
    }
}
