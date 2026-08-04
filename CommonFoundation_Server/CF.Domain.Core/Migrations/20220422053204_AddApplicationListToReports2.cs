using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddApplicationListToReports2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                table: "ApplicationReportEntity");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                table: "ApplicationReportEntity",
                column: "RoleId",
                principalTable: "ReportUILabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                table: "ApplicationReportEntity");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                table: "ApplicationReportEntity",
                column: "RoleId",
                principalTable: "ReportUILabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
