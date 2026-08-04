using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AlertHistoryrelatedAlertTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlertType",
                table: "tblTcAlertHistories");

            migrationBuilder.AddColumn<long>(
                name: "AlertTypeId",
                table: "tblTcAlertHistories",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertHistories_AlertTypeId",
                table: "tblTcAlertHistories",
                column: "AlertTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertHistories_tblTcAlertTypes_AlertTypeId",
                table: "tblTcAlertHistories",
                column: "AlertTypeId",
                principalTable: "tblTcAlertTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertHistories_tblTcAlertTypes_AlertTypeId",
                table: "tblTcAlertHistories");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertHistories_AlertTypeId",
                table: "tblTcAlertHistories");

            migrationBuilder.DropColumn(
                name: "AlertTypeId",
                table: "tblTcAlertHistories");

            migrationBuilder.AddColumn<short>(
                name: "AlertType",
                table: "tblTcAlertHistories",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }
    }
}
