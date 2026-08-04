using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class MakingRealtionOfOrganizationWithDateFormat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DateFormatId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_DateFormatId",
                table: "tblCommonOrganizations",
                column: "DateFormatId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonDateFormates_DateFormatId",
                table: "tblCommonOrganizations",
                column: "DateFormatId",
                principalTable: "tblCommonDateFormates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonDateFormates_DateFormatId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_DateFormatId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "DateFormatId",
                table: "tblCommonOrganizations");
        }
    }
}
