using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class StripConsulMarkersFromQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE interviews.interview_turns
                SET question = btrim(regexp_replace(question, '<(interview_complete|interview_terminated|warning)[^>]*/>', '', 'g'), E' \t\r\n')
                WHERE question ~ '<(interview_complete|interview_terminated|warning)[^>]*/>';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
