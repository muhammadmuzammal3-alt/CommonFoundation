using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddOneToManyRelationOfDownTimeGlobalMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup");

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup",
                column: "DowntimeMessageCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup");

            migrationBuilder.CreateIndex(
                name: "IX_DowntimeCategorySetup_DowntimeMessageCategoryId",
                table: "DowntimeCategorySetup",
                column: "DowntimeMessageCategoryId",
                unique: true);
        }
    }
}
