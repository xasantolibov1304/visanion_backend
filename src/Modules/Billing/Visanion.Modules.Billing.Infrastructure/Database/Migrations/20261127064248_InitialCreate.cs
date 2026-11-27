using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Visanion.Modules.Billing.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "billing");

            migrationBuilder.CreateTable(
                name: "ai_usage_records",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_module = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purpose = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    model_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    input_tokens = table.Column<int>(type: "integer", nullable: false),
                    output_tokens = table.Column<int>(type: "integer", nullable: false),
                    cache_read_tokens = table.Column<int>(type: "integer", nullable: false),
                    cache_write_tokens = table.Column<int>(type: "integer", nullable: false),
                    cost_micro_usd = table.Column<long>(type: "bigint", nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ai_usage_records", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "billing_accounts",
                schema: "billing",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trial_interviews_used = table.Column<int>(type: "integer", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_accounts", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "interview_charges",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<int>(type: "integer", nullable: false),
                    entitlement_id = table.Column<Guid>(type: "uuid", nullable: true),
                    charged_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interview_charges", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "packages",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    kind = table.Column<int>(type: "integer", nullable: false),
                    price_amount = table.Column<long>(type: "bigint", nullable: false),
                    currency = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    interview_credits = table.Column<int>(type: "integer", nullable: true),
                    daily_interview_limit = table.Column<int>(type: "integer", nullable: true),
                    validity_days = table.Column<int>(type: "integer", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_packages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "entitlements",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    package_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<int>(type: "integer", nullable: false),
                    credits_total = table.Column<int>(type: "integer", nullable: true),
                    credits_used = table.Column<int>(type: "integer", nullable: false),
                    daily_interview_limit = table.Column<int>(type: "integer", nullable: true),
                    granted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    granted_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_entitlements", x => x.id);
                    table.ForeignKey(
                        name: "fk_entitlements_billing_accounts_user_id",
                        column: x => x.user_id,
                        principalSchema: "billing",
                        principalTable: "billing_accounts",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_entitlements_packages_package_id",
                        column: x => x.package_id,
                        principalSchema: "billing",
                        principalTable: "packages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "package_translations",
                schema: "billing",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    package_id = table.Column<Guid>(type: "uuid", nullable: false),
                    locale = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_package_translations", x => x.id);
                    table.ForeignKey(
                        name: "fk_package_translations_packages_package_id",
                        column: x => x.package_id,
                        principalSchema: "billing",
                        principalTable: "packages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ai_usage_records_occurred_on_utc",
                schema: "billing",
                table: "ai_usage_records",
                column: "occurred_on_utc");

            migrationBuilder.CreateIndex(
                name: "ix_ai_usage_records_user_id_occurred_on_utc",
                schema: "billing",
                table: "ai_usage_records",
                columns: new[] { "user_id", "occurred_on_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_entitlements_package_id",
                schema: "billing",
                table: "entitlements",
                column: "package_id");

            migrationBuilder.CreateIndex(
                name: "ix_entitlements_user_id_expires_on_utc",
                schema: "billing",
                table: "entitlements",
                columns: new[] { "user_id", "expires_on_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_interview_charges_interview_id",
                schema: "billing",
                table: "interview_charges",
                column: "interview_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_interview_charges_user_id_charged_on_utc",
                schema: "billing",
                table: "interview_charges",
                columns: new[] { "user_id", "charged_on_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_package_translations_package_id_locale",
                schema: "billing",
                table: "package_translations",
                columns: new[] { "package_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_packages_code",
                schema: "billing",
                table: "packages",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_usage_records",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "entitlements",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "interview_charges",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "package_translations",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "billing_accounts",
                schema: "billing");

            migrationBuilder.DropTable(
                name: "packages",
                schema: "billing");
        }
    }
}
