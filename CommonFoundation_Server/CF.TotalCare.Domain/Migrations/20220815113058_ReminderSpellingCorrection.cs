using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class ReminderSpellingCorrection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RemiderAfterTrigger",
                table: "tblTcAlertReminders",
                newName: "ReminderAfterTrigger");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReminderAfterTrigger",
                table: "tblTcAlertReminders",
                newName: "RemiderAfterTrigger");
        }
    }
}
