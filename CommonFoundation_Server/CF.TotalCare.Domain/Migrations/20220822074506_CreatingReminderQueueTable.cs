using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingReminderQueueTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcReminderQueue",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false),
                    AlertId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    SendNotificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecurrentTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Emails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numbers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcReminderQueue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcReminderQueue_tblTcAlerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "tblTcAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcReminderQueue_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderQueue_AlertId",
                table: "tblTcReminderQueue",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcReminderQueue_GlobalMessageId",
                table: "tblTcReminderQueue",
                column: "GlobalMessageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcReminderQueue");
        }
    }
}
