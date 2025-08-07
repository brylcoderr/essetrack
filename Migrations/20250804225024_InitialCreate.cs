using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Front_essetrack.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "id",
                table: "assets",
                newName: "Id");

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "t_district",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "isInserted",
                table: "Surfaces",
                type: "INTEGER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                table: "Surfaces",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "Surfaces",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "Clients",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "AssignedJobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "assets",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_synced",
                table: "Areas",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AssignedJobApi",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    title = table.Column<string>(type: "TEXT", nullable: false),
                    company_job_id = table.Column<int>(type: "INTEGER", nullable: false),
                    inspector_id = table.Column<int>(type: "INTEGER", nullable: false),
                    technical_id = table.Column<int>(type: "INTEGER", nullable: false),
                    description = table.Column<string>(type: "TEXT", nullable: false),
                    status = table.Column<string>(type: "TEXT", nullable: false),
                    rep_reports_id = table.Column<int>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AssignedJobId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignedJobApi", x => x.id);
                    table.ForeignKey(
                        name: "FK_AssignedJobApi_AssignedJobs_AssignedJobId",
                        column: x => x.AssignedJobId,
                        principalTable: "AssignedJobs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssetApi",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    company_id = table.Column<int>(type: "INTEGER", nullable: true),
                    inspection_observation = table.Column<string>(type: "TEXT", nullable: true),
                    inspection_recommendation = table.Column<string>(type: "TEXT", nullable: true),
                    facility = table.Column<string>(type: "TEXT", nullable: true),
                    surface_id = table.Column<int>(type: "INTEGER", nullable: true),
                    dh = table.Column<string>(type: "TEXT", nullable: true),
                    equipment_id = table.Column<string>(type: "TEXT", nullable: true),
                    serial_number = table.Column<string>(type: "TEXT", nullable: true),
                    crn = table.Column<string>(type: "TEXT", nullable: true),
                    national_board = table.Column<string>(type: "TEXT", nullable: true),
                    equipement_description = table.Column<string>(type: "TEXT", nullable: true),
                    equipement_category = table.Column<string>(type: "TEXT", nullable: true),
                    manufacturer = table.Column<string>(type: "TEXT", nullable: true),
                    date_built = table.Column<string>(type: "TEXT", nullable: true),
                    manway = table.Column<string>(type: "TEXT", nullable: true),
                    status = table.Column<string>(type: "TEXT", nullable: true),
                    service = table.Column<string>(type: "TEXT", nullable: true),
                    inspection_type = table.Column<string>(type: "TEXT", nullable: true),
                    asset_type_id = table.Column<int>(type: "INTEGER", nullable: true),
                    last_inspection_date = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    next_inspection_date = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    a_number = table.Column<string>(type: "TEXT", nullable: true),
                    cmp_owner_id = table.Column<int>(type: "INTEGER", nullable: true),
                    client_type = table.Column<string>(type: "TEXT", nullable: true),
                    client_name = table.Column<string>(type: "TEXT", nullable: true),
                    surface_title = table.Column<string>(type: "TEXT", nullable: true),
                    area_title = table.Column<string>(type: "TEXT", nullable: true),
                    district_title = table.Column<string>(type: "TEXT", nullable: true),
                    AssignedJobApiid = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetApi", x => x.id);
                    table.ForeignKey(
                        name: "FK_AssetApi_AssignedJobApi_AssignedJobApiid",
                        column: x => x.AssignedJobApiid,
                        principalTable: "AssignedJobApi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetApi_AssignedJobApiid",
                table: "AssetApi",
                column: "AssignedJobApiid");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedJobApi_AssignedJobId",
                table: "AssignedJobApi",
                column: "AssignedJobId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetApi");

            migrationBuilder.DropTable(
                name: "AssignedJobApi");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "t_district");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "Surfaces");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "AssignedJobs");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "assets");

            migrationBuilder.DropColumn(
                name: "is_synced",
                table: "Areas");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "assets",
                newName: "id");

            migrationBuilder.AlterColumn<bool>(
                name: "isInserted",
                table: "Surfaces",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "AreaId",
                table: "Surfaces",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);
        }
    }
}
