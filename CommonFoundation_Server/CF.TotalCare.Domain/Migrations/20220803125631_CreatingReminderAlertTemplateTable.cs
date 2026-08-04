using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingReminderAlertTemplateTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcReminderAlertTemplates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertTemplateId = table.Column<long>(type: "bigint", nullable: false),
                    AlertReminderId = table.Column<long>(type: "bigint", nullable: false),
                    IsEnable = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcReminderAlertTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcReminderAlertTemplates_tblTcAlertReminders_AlertReminderId",
                        column: x => x.AlertReminderId,
                        principalTable: "tblTcAlertReminders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcReminderAlertTemplates_tblTcAlertTemplates_AlertTemplateId",
                        column: x => x.AlertTemplateId,
                        principalTable: "tblTcAlertTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderAlertTemplates_AlertReminderId",
                table: "tblTcReminderAlertTemplates",
                column: "AlertReminderId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderAlertTemplates_AlertTemplateId",
                table: "tblTcReminderAlertTemplates",
                column: "AlertTemplateId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcReminderAlertTemplates");
        }
    }
}
