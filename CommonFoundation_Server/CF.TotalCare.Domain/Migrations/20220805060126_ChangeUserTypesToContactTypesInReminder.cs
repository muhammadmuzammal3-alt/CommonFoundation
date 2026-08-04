using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class ChangeUserTypesToContactTypesInReminder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcReminderUserTypes");

            migrationBuilder.CreateTable(
                name: "tblTcReminderContactTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertReminderId = table.Column<long>(type: "bigint", nullable: false),
                    ContactTypesId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcReminderContactTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcReminderContactTypes_tblTcAlertReminders_AlertReminderId",
                        column: x => x.AlertReminderId,
                        principalTable: "tblTcAlertReminders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderContactTypes_AlertReminderId",
                table: "tblTcReminderContactTypes",
                column: "AlertReminderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcReminderContactTypes");

            migrationBuilder.CreateTable(
                name: "tblTcReminderUserTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertReminderId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UserTypesId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcReminderUserTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcReminderUserTypes_tblTcAlertReminders_AlertReminderId",
                        column: x => x.AlertReminderId,
                        principalTable: "tblTcAlertReminders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcReminderUserTypes_tblTcUserTypes_UserTypesId",
                        column: x => x.UserTypesId,
                        principalTable: "tblTcUserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderUserTypes_AlertReminderId",
                table: "tblTcReminderUserTypes",
                column: "AlertReminderId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderUserTypes_UserTypesId",
                table: "tblTcReminderUserTypes",
                column: "UserTypesId");
        }
    }
}
