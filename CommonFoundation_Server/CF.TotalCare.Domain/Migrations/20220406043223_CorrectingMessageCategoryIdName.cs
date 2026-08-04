using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingMessageCategoryIdName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessageCategories_GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropColumn(
                name: "GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_MessageCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                column: "MessageCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_MessageCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                column: "MessageCategoryId",
                principalTable: "tblTCGlobalCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_MessageCategoryId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicesRulesMessageCategories_MessageCategoryId",
                table: "tblTCServicesRulesMessageCategories");

            migrationBuilder.AddColumn<long>(
                name: "GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicesRulesMessageCategories_GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                column: "GlobalCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRulesMessageCategories_tblTCGlobalCategories_GlobalCategoryId",
                table: "tblTCServicesRulesMessageCategories",
                column: "GlobalCategoryId",
                principalTable: "tblTCGlobalCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
