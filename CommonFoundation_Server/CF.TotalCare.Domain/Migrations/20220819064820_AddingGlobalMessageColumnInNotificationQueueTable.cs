using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingGlobalMessageColumnInNotificationQueueTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "GlobalMessageId",
                table: "tblTcNotificationQueue",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcNotificationQueue_GlobalMessageId",
                table: "tblTcNotificationQueue",
                column: "GlobalMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcNotificationQueue_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTcNotificationQueue",
                column: "GlobalMessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcNotificationQueue_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTcNotificationQueue");

            migrationBuilder.DropIndex(
                name: "IX_tblTcNotificationQueue_GlobalMessageId",
                table: "tblTcNotificationQueue");

            migrationBuilder.DropColumn(
                name: "GlobalMessageId",
                table: "tblTcNotificationQueue");
        }
    }
}
