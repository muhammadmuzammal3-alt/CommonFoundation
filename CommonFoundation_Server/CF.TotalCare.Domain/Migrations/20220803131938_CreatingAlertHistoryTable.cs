using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class CreatingAlertHistoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTcAlertHistories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertWasSent = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlertId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false),
                    CommunicationChannelId = table.Column<long>(type: "bigint", nullable: false),
                    AlertType = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTcAlertHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTcAlertHistories_tblTcAlerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "tblTcAlerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcAlertHistories_tblTcCommunicationChannels_CommunicationChannelId",
                        column: x => x.CommunicationChannelId,
                        principalTable: "tblTcCommunicationChannels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblTcAlertHistories_tblTCGlobalMessages_GlobalMessageId",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertHistories_AlertId",
                table: "tblTcAlertHistories",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertHistories_CommunicationChannelId",
                table: "tblTcAlertHistories",
                column: "CommunicationChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertHistories_GlobalMessageId",
                table: "tblTcAlertHistories",
                column: "GlobalMessageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTcAlertHistories");
        }
    }
}
