using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingServicesIdNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRules_tblTCServices_ServicesId",
                table: "tblTCServicesRules");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "tblTCServicesRules");

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesRules",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRules_tblTCServices_ServicesId",
                table: "tblTCServicesRules",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesRules_tblTCServices_ServicesId",
                table: "tblTCServicesRules");

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesRules",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "ServiceId",
                table: "tblTCServicesRules",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesRules_tblTCServices_ServicesId",
                table: "tblTCServicesRules",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
