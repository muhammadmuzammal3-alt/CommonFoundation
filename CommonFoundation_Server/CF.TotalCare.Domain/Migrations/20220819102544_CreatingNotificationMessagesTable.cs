using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingNotificationMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcNotificationMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertMessagesId = table.Column<long>(type: "bigint", nullable: false),
                    NotificationQueueId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcNotificationMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcNotificationMessages_tblTcAlertMessages_AlertMessagesId",
                        column: x => x.AlertMessagesId,
                        principalTable: "tblTcAlertMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcNotificationMessages_tblTcNotificationQueue_NotificationQueueId",
                        column: x => x.NotificationQueueId,
                        principalTable: "tblTcNotificationQueue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcNotificationMessages_AlertMessagesId",
                table: "tblTcNotificationMessages",
                column: "AlertMessagesId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcNotificationMessages_NotificationQueueId",
                table: "tblTcNotificationMessages",
                column: "NotificationQueueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcNotificationMessages");
        }
    }
}
