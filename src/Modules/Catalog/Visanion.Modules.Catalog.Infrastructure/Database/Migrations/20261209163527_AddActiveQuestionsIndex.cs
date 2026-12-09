using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Catalog.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddActiveQuestionsIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_questions_visa_type_id_is_active_sort_order",
                schema: "catalog",
                table: "questions",
                columns: new[] { "visa_type_id", "is_active", "sort_order" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_questions_visa_type_id_is_active_sort_order",
                schema: "catalog",
                table: "questions");
        }
    }
}
