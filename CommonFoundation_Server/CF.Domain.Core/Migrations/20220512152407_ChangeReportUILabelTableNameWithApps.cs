using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangeReportUILabelTableNameWithApps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                delete from ApplicationReportEntity
                delete from RolesReport
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_Roles_RoleEntityId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_RoleEntityId",
                table: "RolesReport");

            migrationBuilder.DropColumn(
                name: "RoleEntityId",
                table: "RolesReport");

            migrationBuilder.AddColumn<int>(
                name: "ReportEntityId",
                table: "ApplicationReportEntity",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_ReportId",
                table: "RolesReport",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_RoleId",
                table: "RolesReport",
                column: "RoleId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_Reports_ReportId",
                table: "RolesReport",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_Roles_RoleId",
                table: "RolesReport",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationReportEntity_Reports_ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_Reports_ReportId",
                table: "RolesReport");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesReport_Roles_RoleId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_ReportId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_RolesReport_RoleId",
                table: "RolesReport");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationReportEntity_ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.DropColumn(
                name: "ReportEntityId",
                table: "ApplicationReportEntity");

            migrationBuilder.AddColumn<int>(
                name: "RoleEntityId",
                table: "RolesReport",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesReport_RoleEntityId",
                table: "RolesReport",
                column: "RoleEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesReport_Roles_RoleEntityId",
                table: "RolesReport",
                column: "RoleEntityId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
