using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class RemoveErrorAndWariningFromNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Error",
                table: "tblTcAlertNotifications");

            migrationBuilder.DropColumn(
                name: "Warning",
                table: "tblTcAlertNotifications");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Error",
                table: "tblTcAlertNotifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Warning",
                table: "tblTcAlertNotifications",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
