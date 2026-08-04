using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingReminderInPreReminderQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AlertReminderId",
                table: "tblTcReminderQueue",
                type: "bigint",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderQueue_AlertReminderId",
                table: "tblTcReminderQueue",
                column: "AlertReminderId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcReminderQueue_tblTcAlertReminders_AlertReminderId",
                table: "tblTcReminderQueue",
                column: "AlertReminderId",
                principalTable: "tblTcAlertReminders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcReminderQueue_tblTcAlertReminders_AlertReminderId",
                table: "tblTcReminderQueue");

            migrationBuilder.DropIndex(
                name: "IX_tblTcReminderQueue_AlertReminderId",
                table: "tblTcReminderQueue");

            migrationBuilder.DropColumn(
                name: "AlertReminderId",
                table: "tblTcReminderQueue");
        }
    }
}
