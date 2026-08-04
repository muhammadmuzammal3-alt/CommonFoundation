using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingReminderMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcReminderMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertMessagesId = table.Column<long>(type: "bigint", nullable: false),
                    ReminderQueueId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcReminderMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcReminderMessages_tblTcAlertMessages_AlertMessagesId",
                        column: x => x.AlertMessagesId,
                        principalTable: "tblTcAlertMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcReminderMessages_tblTcReminderQueue_ReminderQueueId",
                        column: x => x.ReminderQueueId,
                        principalTable: "tblTcReminderQueue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderMessages_AlertMessagesId",
                table: "tblTcReminderMessages",
                column: "AlertMessagesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderMessages_ReminderQueueId",
                table: "tblTcReminderMessages",
                column: "ReminderQueueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcReminderMessages");
        }
    }
}
