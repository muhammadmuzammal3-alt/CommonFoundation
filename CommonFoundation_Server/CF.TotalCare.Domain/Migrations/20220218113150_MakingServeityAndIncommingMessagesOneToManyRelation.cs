using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class MakingServeityAndIncommingMessagesOneToManyRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "SeverityId",
                table: "tblTCIncommingMessages",
                type: "bigint",
                nullable: false,
                comment: "info/warning/error",
                oldClrType: typeof(short),
                oldType: "smallint",
                oldComment: "info/warning/error");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCIncommingMessages_SeverityId",
                table: "tblTCIncommingMessages",
                column: "SeverityId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCIncommingMessages_tblTcmessageSeverity_SeverityId",
                table: "tblTCIncommingMessages",
                column: "SeverityId",
                principalTable: "tblTcmessageSeverity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCIncommingMessages_tblTcmessageSeverity_SeverityId",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCIncommingMessages_SeverityId",
                table: "tblTCIncommingMessages");

            migrationBuilder.AlterColumn<short>(
                name: "SeverityId",
                table: "tblTCIncommingMessages",
                type: "smallint",
                nullable: false,
                comment: "info/warning/error",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "info/warning/error");
        }
    }
}
