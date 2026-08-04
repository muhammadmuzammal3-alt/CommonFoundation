using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingNotificationIdColumnInAlert : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AlertNotificationId",
                table: "tblTcAlerts",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlerts_AlertNotificationId",
                table: "tblTcAlerts",
                column: "AlertNotificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts",
                column: "AlertNotificationId",
                principalTable: "tblTcAlertNotifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlerts_AlertNotificationId",
                table: "tblTcAlerts");

            migrationBuilder.DropColumn(
                name: "AlertNotificationId",
                table: "tblTcAlerts");
        }
    }
}
