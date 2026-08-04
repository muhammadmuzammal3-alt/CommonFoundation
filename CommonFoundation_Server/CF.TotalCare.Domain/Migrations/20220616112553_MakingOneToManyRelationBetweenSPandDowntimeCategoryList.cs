using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class MakingOneToManyRelationBetweenSPandDowntimeCategoryList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DowntimeMessageCategoryId",
                table: "tblTCServicePoints",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicePoints_DowntimeMessageCategoryId",
                table: "tblTCServicePoints",
                column: "DowntimeMessageCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicePoints_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTCServicePoints",
                column: "DowntimeMessageCategoryId",
                principalTable: "tblTcDowntimeMessageCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicePoints_tblTcDowntimeMessageCategory_DowntimeMessageCategoryId",
                table: "tblTCServicePoints");

            migrationBuilder.DropIndex(
                name: "IX_tblTCServicePoints_DowntimeMessageCategoryId",
                table: "tblTCServicePoints");

            migrationBuilder.DropColumn(
                name: "DowntimeMessageCategoryId",
                table: "tblTCServicePoints");
        }
    }
}
