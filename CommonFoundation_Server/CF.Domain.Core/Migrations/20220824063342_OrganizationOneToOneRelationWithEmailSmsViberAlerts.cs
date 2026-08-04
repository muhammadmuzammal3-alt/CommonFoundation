using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class OrganizationOneToOneRelationWithEmailSmsViberAlerts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmailAlertId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SMSAlertId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ViberAlertId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_EmailAlertId",
                table: "tblCommonOrganizations",
                column: "EmailAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_SMSAlertId",
                table: "tblCommonOrganizations",
                column: "SMSAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_ViberAlertId",
                table: "tblCommonOrganizations",
                column: "ViberAlertId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonEmailAlerts_EmailAlertId",
                table: "tblCommonOrganizations",
                column: "EmailAlertId",
                principalTable: "tblCommonEmailAlerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonSMSAlerts_SMSAlertId",
                table: "tblCommonOrganizations",
                column: "SMSAlertId",
                principalTable: "tblCommonSMSAlerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonViberAlerts_ViberAlertId",
                table: "tblCommonOrganizations",
                column: "ViberAlertId",
                principalTable: "tblCommonViberAlerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonEmailAlerts_EmailAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonSMSAlerts_SMSAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonViberAlerts_ViberAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_EmailAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_SMSAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_ViberAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "EmailAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "SMSAlertId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "ViberAlertId",
                table: "tblCommonOrganizations");
        }
    }
}
