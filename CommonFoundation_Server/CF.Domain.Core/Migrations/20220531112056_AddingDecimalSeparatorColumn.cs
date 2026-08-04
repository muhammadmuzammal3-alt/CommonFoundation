using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddingDecimalSeparatorColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId",
                table: "tblCommonOrganizations");

            migrationBuilder.AddColumn<int>(
                name: "DecimalSeparatorId",
                table: "tblCommonOrganizations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_DecimalSeparatorId",
                table: "tblCommonOrganizations",
                column: "DecimalSeparatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators",
                table: "tblCommonOrganizations",
                column: "ThousandSeparatorId",
                principalTable: "tblCommonThousandSeparators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators1",
                table: "tblCommonOrganizations",
                column: "DecimalSeparatorId",
                principalTable: "tblCommonThousandSeparators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators",
                table: "tblCommonOrganizations");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators1",
                table: "tblCommonOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonOrganizations_DecimalSeparatorId",
                table: "tblCommonOrganizations");

            migrationBuilder.DropColumn(
                name: "DecimalSeparatorId",
                table: "tblCommonOrganizations");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonOrganizations_tblCommonThousandSeparators_ThousandSeparatorId",
                table: "tblCommonOrganizations",
                column: "ThousandSeparatorId",
                principalTable: "tblCommonThousandSeparators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
