using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Workora.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MembershipAndPortalContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "covered_hours",
                table: "bookings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "desk_date",
                table: "bookings",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "member_discount",
                table: "bookings",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "membership_id",
                table: "bookings",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "memberships",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    plan_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    branch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ends_before = table.Column<DateOnly>(type: "date", nullable: false),
                    desk_days = table.Column<int>(type: "integer", nullable: true),
                    meeting_hours = table.Column<int>(type: "integer", nullable: false),
                    amount_paid = table.Column<int>(type: "integer", nullable: false),
                    payment_method = table.Column<string>(type: "text", nullable: false),
                    usage_version = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_memberships", x => x.id);
                    table.CheckConstraint("ck_membership_term", "starts_on < ends_before");
                    table.CheckConstraint("ck_membership_values", "amount_paid >= 0 AND meeting_hours >= 0 AND (desk_days IS NULL OR desk_days > 0)");
                    table.ForeignKey(
                        name: "FK_memberships_branches_branch_id",
                        column: x => x.branch_id,
                        principalTable: "branches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_memberships_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                ALTER TABLE memberships ADD CONSTRAINT exclude_overlapping_memberships
                EXCLUDE USING gist (user_id WITH =, daterange(starts_on, ends_before, '[)') WITH &&);
                """);

            migrationBuilder.CreateTable(
                name: "portal_publications",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    revision = table.Column<Guid>(type: "uuid", nullable: false),
                    content = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portal_publications", x => x.id);
                    table.CheckConstraint("ck_single_publication", "id = 1");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_membership_id",
                table: "bookings",
                column: "membership_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bookings_membership",
                table: "bookings",
                sql: "(membership_id IS NULL AND covered_hours = 0 AND member_discount = 0) OR (membership_id IS NOT NULL AND covered_hours BETWEEN 1 AND 24 AND member_discount >= 0)");

            migrationBuilder.CreateIndex(
                name: "IX_memberships_branch_id",
                table: "memberships",
                column: "branch_id");

            migrationBuilder.CreateIndex(
                name: "IX_memberships_user_id_ends_before",
                table: "memberships",
                columns: new[] { "user_id", "ends_before" });

            migrationBuilder.AddForeignKey(
                name: "FK_bookings_memberships_membership_id",
                table: "bookings",
                column: "membership_id",
                principalTable: "memberships",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bookings_memberships_membership_id",
                table: "bookings");

            migrationBuilder.DropTable(
                name: "memberships");

            migrationBuilder.DropTable(
                name: "portal_publications");

            migrationBuilder.DropIndex(
                name: "IX_bookings_membership_id",
                table: "bookings");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bookings_membership",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "covered_hours",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "desk_date",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "member_discount",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "membership_id",
                table: "bookings");
        }
    }
}
