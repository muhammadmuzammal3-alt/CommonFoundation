using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ConnectionSecurityWithEmailRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ConnectionSecurity",
                table: "tblCommonEmailAlerts",
                newName: "ConnectionSecurityId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonEmailAlerts_ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                column: "ConnectionSecurityId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                column: "ConnectionSecurityId",
                principalTable: "tblCommonConnectionSecurities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonEmailAlerts_tblCommonConnectionSecurities_ConnectionSecurityId",
                table: "tblCommonEmailAlerts");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonEmailAlerts_ConnectionSecurityId",
                table: "tblCommonEmailAlerts");

            migrationBuilder.RenameColumn(
                name: "ConnectionSecurityId",
                table: "tblCommonEmailAlerts",
                newName: "ConnectionSecurity");
        }
    }
}
