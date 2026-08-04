using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class EncodingWithSMSRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Encoding",
                table: "tblCommonSMSAlerts",
                newName: "EncodingId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonSMSAlerts_EncodingId",
                table: "tblCommonSMSAlerts",
                column: "EncodingId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts",
                column: "EncodingId",
                principalTable: "tblCommonEncodings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonSMSAlerts_tblCommonEncodings_EncodingId",
                table: "tblCommonSMSAlerts");

            migrationBuilder.DropIndex(
                name: "IX_tblCommonSMSAlerts_EncodingId",
                table: "tblCommonSMSAlerts");

            migrationBuilder.RenameColumn(
                name: "EncodingId",
                table: "tblCommonSMSAlerts",
                newName: "Encoding");
        }
    }
}
