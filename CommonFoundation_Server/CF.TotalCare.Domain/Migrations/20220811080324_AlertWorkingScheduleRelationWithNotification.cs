using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AlertWorkingScheduleRelationWithNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkingSchedule",
                table: "tblTcAlertNotifications");

            migrationBuilder.AddColumn<long>(
                name: "AlertWorkingScheduleId",
                table: "tblTcAlertNotifications",
                type: "bigint",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertNotifications_AlertWorkingScheduleId",
                table: "tblTcAlertNotifications",
                column: "AlertWorkingScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertNotifications_tblTcAlertWorkingSchedules_AlertWorkingScheduleId",
                table: "tblTcAlertNotifications",
                column: "AlertWorkingScheduleId",
                principalTable: "tblTcAlertWorkingSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertNotifications_tblTcAlertWorkingSchedules_AlertWorkingScheduleId",
                table: "tblTcAlertNotifications");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertNotifications_AlertWorkingScheduleId",
                table: "tblTcAlertNotifications");

            migrationBuilder.DropColumn(
                name: "AlertWorkingScheduleId",
                table: "tblTcAlertNotifications");

            migrationBuilder.AddColumn<bool>(
                name: "WorkingSchedule",
                table: "tblTcAlertNotifications",
                type: "bit",
                nullable: true);
        }
    }
}
