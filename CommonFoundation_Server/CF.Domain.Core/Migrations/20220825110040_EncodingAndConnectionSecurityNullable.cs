using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class EncodingAndConnectionSecurityNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts");

            migrationBuilder.AlterColumn<int>(
                name: "EncodingId",
                table: "tblCommonSMSAlerts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                column: "ConnectionSecurityId",
                principalTable: "tblCommonConnectionSecurities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts",
                column: "EncodingId",
                principalTable: "tblCommonEncodings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts");

            migrationBuilder.AlterColumn<int>(
                name: "EncodingId",
                table: "tblCommonSMSAlerts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                column: "ConnectionSecurityId",
                principalTable: "tblCommonConnectionSecurities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts",
                column: "EncodingId",
                principalTable: "tblCommonEncodings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
