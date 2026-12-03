using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Interviews.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddSocketTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "socket_tickets",
                schema: "interviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose = table.Column<int>(type: "integer", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_socket_tickets", x => x.id);
                    table.ForeignKey(
                        name: "fk_socket_tickets_interviews_interview_id",
                        column: x => x.interview_id,
                        principalSchema: "interviews",
                        principalTable: "interviews",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_socket_tickets_expires_on_utc",
                schema: "interviews",
                table: "socket_tickets",
                column: "expires_on_utc");

            migrationBuilder.CreateIndex(
                name: "ix_socket_tickets_interview_id",
                schema: "interviews",
                table: "socket_tickets",
                column: "interview_id");

            migrationBuilder.CreateIndex(
                name: "ix_socket_tickets_token_hash",
                schema: "interviews",
                table: "socket_tickets",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_socket_tickets_user_id",
                schema: "interviews",
                table: "socket_tickets",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "socket_tickets",
                schema: "interviews");
        }
    }
}
