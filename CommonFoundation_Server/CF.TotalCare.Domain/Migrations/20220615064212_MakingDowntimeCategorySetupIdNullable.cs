using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class MakingDowntimeCategorySetupIdNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages");

            migrationBuilder.AlterColumn<long>(
                name: "DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                column: "DowntimeCategorySetupId",
                principalTable: "tblTcDowntimeCategorySetup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages");

            migrationBuilder.AlterColumn<long>(
                name: "DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcDowntimeCategorySetup_DowntimeCategorySetupId",
                table: "tblTCGlobalMessages",
                column: "DowntimeCategorySetupId",
                principalTable: "tblTcDowntimeCategorySetup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
