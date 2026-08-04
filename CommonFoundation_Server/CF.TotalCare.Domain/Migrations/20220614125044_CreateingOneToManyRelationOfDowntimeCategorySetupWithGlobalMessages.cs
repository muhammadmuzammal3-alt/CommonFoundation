using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreateingOneToManyRelationOfDowntimeCategorySetupWithGlobalMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: true,
                defaultValue: 0L);

            migrationBuilder.Sql(@"
                UPDATE tblTCGlobalMessages SET DowntimeCategorySetupId = (Select max(Id) from tblTcDowntimeCategorySetup);

            ");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalMessages_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                column: "DowntimeCategorySetupId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                column: "DowntimeCategorySetupId",
                principalTable: "tblTcDowntimeCategorySetup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCGlobalMessages_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropColumn(
                name: "DowntimeCategorySetupId",
                table: "tblTCGlobalMessages");
        }
    }
}
