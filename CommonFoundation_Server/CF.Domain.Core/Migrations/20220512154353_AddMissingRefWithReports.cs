using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddMissingRefWithReports : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Reports_ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropColumn(
                name: "ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_Reports_ReportId",
                table: "ApplicationReportEntity",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Reports_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_ReportId",
                table: "ApplicationReportEntity");

            migrationBuilder.AddColumn<int>(
                name: "ReportEntityId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationReportEntity_ReportEntityId",
                table: "ApplicationReportEntity",
                column: "ReportEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationReportEntity_Reports_ReportEntityId",
                table: "ApplicationReportEntity",
                column: "ReportEntityId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
