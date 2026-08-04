using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CorrectingServicePointAndGroupNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId",
                table: "tblTCServicesServicePointGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesServicePoints_tblTCServices_ServicesId",
                table: "tblTCServicesServicePoints");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "tblTCServicesServicePoints");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "tblTCServicesServicePointGroups");

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesServicePoints",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesServicePointGroups",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId",
                table: "tblTCServicesServicePointGroups",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesServicePoints_tblTCServices_ServicesId",
                table: "tblTCServicesServicePoints",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId",
                table: "tblTCServicesServicePointGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCServicesServicePoints_tblTCServices_ServicesId",
                table: "tblTCServicesServicePoints");

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesServicePoints",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "ServiceId",
                table: "tblTCServicesServicePoints",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<long>(
                name: "ServicesId",
                table: "tblTCServicesServicePointGroups",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "ServiceId",
                table: "tblTCServicesServicePointGroups",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesServicePointGroups_tblTCServices_ServicesId",
                table: "tblTCServicesServicePointGroups",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCServicesServicePoints_tblTCServices_ServicesId",
                table: "tblTCServicesServicePoints",
                column: "ServicesId",
                principalTable: "tblTCServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
