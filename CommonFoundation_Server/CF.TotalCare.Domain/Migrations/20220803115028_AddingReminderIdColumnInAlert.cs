using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingReminderIdColumnInAlert : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts");

            migrationBuilder.AlterColumn<long>(
                name: "AlertNotificationId",
                table: "tblTcAlerts",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "AlertReminderId",
                table: "tblTcAlerts",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlerts_AlertReminderId",
                table: "tblTcAlerts",
                column: "AlertReminderId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts",
                column: "AlertNotificationId",
                principalTable: "tblTcAlertNotifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId",
                table: "tblTcAlerts",
                column: "AlertReminderId",
                principalTable: "tblTcAlertReminders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId",
                table: "tblTcAlerts");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlerts_AlertReminderId",
                table: "tblTcAlerts");

            migrationBuilder.DropColumn(
                name: "AlertReminderId",
                table: "tblTcAlerts");

            migrationBuilder.AlterColumn<long>(
                name: "AlertNotificationId",
                table: "tblTcAlerts",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertNotifications_AlertNotificationId",
                table: "tblTcAlerts",
                column: "AlertNotificationId",
                principalTable: "tblTcAlertNotifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
