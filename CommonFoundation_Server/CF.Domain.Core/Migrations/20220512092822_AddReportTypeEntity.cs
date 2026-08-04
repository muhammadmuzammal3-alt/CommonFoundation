using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddReportTypeEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ReportUILabel",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActivated",
                table: "ReportUILabel",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReportMenuName",
                table: "ReportUILabel",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReportTypeId",
                table: "ReportUILabel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReportType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportUILabel_ReportTypeId",
                table: "ReportUILabel",
                column: "ReportTypeId",
                unique: false,
                filter: "[ReportTypeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportUILabel_ReportType_ReportTypeId",
                table: "ReportUILabel",
                column: "ReportTypeId",
                principalTable: "ReportType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"insert into ReportType ([Type], IsActive, CreatedAt, UpdatedAt) values ('Static Reports', 1, 0, 0) ");

            migrationBuilder.Sql(@"update ReportUILabel set ReportTypeId = 1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportUILabel_ReportType_ReportTypeId",
                table: "ReportUILabel");

            migrationBuilder.DropTable(
                name: "ReportType");

            migrationBuilder.DropIndex(
                name: "IX_ReportUILabel_ReportTypeId",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "IsActivated",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "ReportMenuName",
                table: "ReportUILabel");

            migrationBuilder.DropColumn(
                name: "ReportTypeId",
                table: "ReportUILabel");
        }
    }
}
