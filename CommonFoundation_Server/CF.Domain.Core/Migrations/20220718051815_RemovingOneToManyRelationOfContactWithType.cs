using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class RemovingOneToManyRelationOfContactWithType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonContacts_tblCommonContactTypes_ContactTypeId",
                table: "tblCommonContacts");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonContacts_ContactTypeId",
                table: "tblCommonContacts");

            migrationBuilder.DropColumn(
                name: "ContactTypeId",
                table: "tblCommonContacts");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ContactTypeId",
                table: "tblCommonContacts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonContacts_ContactTypeId",
                table: "tblCommonContacts",
                column: "ContactTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonContacts_tblCommonContactTypes_ContactTypeId",
                table: "tblCommonContacts",
                column: "ContactTypeId",
                principalTable: "tblCommonContactTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
