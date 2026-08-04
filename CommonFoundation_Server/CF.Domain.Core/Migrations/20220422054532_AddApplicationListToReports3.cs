using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddApplicationListToReports3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_RoleId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_RoleId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "ApplicationReportEntity");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_ApplicationId",
                table: "ApplicationReportEntity",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ApplicationId",
                table: "ApplicationReportEntity",
                column: "ApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId",
                principalTable: "ReportUILabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Applications_ApplicationId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_ReportUILabel_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_ApplicationId",
                table: "ApplicationReportEntity");

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_RoleId",
                table: "ApplicationReportEntity",
                column: "RoleId");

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
    }
}
