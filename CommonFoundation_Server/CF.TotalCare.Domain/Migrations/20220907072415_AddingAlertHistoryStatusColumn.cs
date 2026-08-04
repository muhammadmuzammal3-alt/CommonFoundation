using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingAlertHistoryStatusColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AlertHistoryStatusId",
                table: "tblTcAlertHistories",
                type: "bigint",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertHistories_AlertHistoryStatusId",
                table: "tblTcAlertHistories",
                column: "AlertHistoryStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertHistories_tblTcAlertHistoryStatuses_AlertHistoryStatusId",
                table: "tblTcAlertHistories",
                column: "AlertHistoryStatusId",
                principalTable: "tblTcAlertHistoryStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertHistories_tblTcAlertHistoryStatuses_AlertHistoryStatusId",
                table: "tblTcAlertHistories");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertHistories_AlertHistoryStatusId",
                table: "tblTcAlertHistories");

            migrationBuilder.DropColumn(
                name: "AlertHistoryStatusId",
                table: "tblTcAlertHistories");
        }
    }
}
