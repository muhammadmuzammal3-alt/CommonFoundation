using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class RemoveReminderFKfromAlert : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId",
                table: "tblTcAlerts");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlerts_AlertReminderId",
                table: "tblTcAlerts");

            migrationBuilder.DropColumn(
                name: "AlertReminderId",
                table: "tblTcAlerts");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "FK_tblTcAlerts_tblTcAlertReminders_AlertReminderId",
                table: "tblTcAlerts",
                column: "AlertReminderId",
                principalTable: "tblTcAlertReminders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
