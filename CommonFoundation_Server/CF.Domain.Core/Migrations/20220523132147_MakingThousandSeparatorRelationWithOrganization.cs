using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class MakingThousandSeparatorRelationWithOrganization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThousandSeparatorId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_ThousandSeparatorId",
                table: "tblCommonOrganizations",
                column: "ThousandSeparatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId",
                table: "tblCommonOrganizations",
                column: "ThousandSeparatorId",
                principalTable: "tblCommonThousandSeparators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_ThousandSeparatorId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "ThousandSeparatorId",
                table: "tblCommonOrganizations");
        }
    }
}
