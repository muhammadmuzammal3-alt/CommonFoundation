using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AlertWorkingScheduleRelationWithReminder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkingSchedule",
                table: "tblTcAlertReminders");

            migrationBuilder.AddColumn<long>(
                name: "AlertWorkingScheduleId",
                table: "tblTcAlertReminders",
                type: "bigint",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertReminders_AlertWorkingScheduleId",
                table: "tblTcAlertReminders",
                column: "AlertWorkingScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertReminders_tblTcAlertWorkingSchedules_AlertWorkingScheduleId",
                table: "tblTcAlertReminders",
                column: "AlertWorkingScheduleId",
                principalTable: "tblTcAlertWorkingSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertReminders_tblTcAlertWorkingSchedules_AlertWorkingScheduleId",
                table: "tblTcAlertReminders");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertReminders_AlertWorkingScheduleId",
                table: "tblTcAlertReminders");

            migrationBuilder.DropColumn(
                name: "AlertWorkingScheduleId",
                table: "tblTcAlertReminders");

            migrationBuilder.AddColumn<bool>(
                name: "WorkingSchedule",
                table: "tblTcAlertReminders",
                type: "bit",
                nullable: true);
        }
    }
}
