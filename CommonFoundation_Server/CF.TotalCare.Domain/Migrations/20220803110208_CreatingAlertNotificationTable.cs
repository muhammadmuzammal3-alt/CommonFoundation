using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertNotificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcAlertNotifications",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SendNotification = table.Column<bool>(type: "bit", nullable: false),
                    UponTriggered = table.Column<bool>(type: "bit", nullable: false),
                    TriggerAfter = table.Column<TimeSpan>(type: "time", nullable: true),
                    IgnoreAlert = table.Column<bool>(type: "bit", nullable: false),
                    IgnoreAlertTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    WorkingSchedule = table.Column<bool>(type: "bit", nullable: true),
                    SendNotificationInActive = table.Column<bool>(type: "bit", nullable: false),
                    Error = table.Column<bool>(type: "bit", nullable: false),
                    Warning = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcAlertNotifications", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcAlertNotifications");
        }
    }
}
