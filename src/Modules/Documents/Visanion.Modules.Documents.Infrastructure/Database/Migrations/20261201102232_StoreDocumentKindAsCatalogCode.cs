using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Documents.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class StoreDocumentKindAsCatalogCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "kind",
                schema: "documents",
                table: "documents",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "kind",
                schema: "documents",
                table: "documents",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64);
        }
    }
}
