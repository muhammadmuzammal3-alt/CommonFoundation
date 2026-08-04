using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class addGMobjectInRecievingANewMessage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tblTCIncommingMessages_GlobalMessageId",
                table: "tblTCIncommingMessages",
                column: "GlobalMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCIncommingMessages_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTCIncommingMessages",
                column: "GlobalMessageId",
                principalTable: "tblTCGlobalMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCIncommingMessages_tblTCGlobalMessages_GlobalMessageId",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCIncommingMessages_GlobalMessageId",
                table: "tblTCIncommingMessages");
        }
    }
}
