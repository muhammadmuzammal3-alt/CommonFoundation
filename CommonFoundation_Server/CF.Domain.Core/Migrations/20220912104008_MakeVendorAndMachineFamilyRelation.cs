using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class MakeVendorAndMachineFamilyRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VendorId",
                table: "tblCommonMachineFamilies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineFamilies_VendorId",
                table: "tblCommonMachineFamilies",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonMachineFamilies_tblCommonVendors_VendorId",
                table: "tblCommonMachineFamilies",
                column: "VendorId",
                principalTable: "tblCommonVendors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonMachineFamilies_tblCommonVendors_VendorId",
                table: "tblCommonMachineFamilies");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonMachineFamilies_VendorId",
                table: "tblCommonMachineFamilies");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "tblCommonMachineFamilies");
        }
    }
}
