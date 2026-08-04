using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class OneToManyRelationOfChannelEmailWithTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CommunicationChannelEmailId",
                table: "tblTcAlertTemplates",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelEmailId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelEmailId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelEmails_CommunicationChannelEmailId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelEmailId",
                principalTable: "tblTcCommunicationChannelEmails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelEmails_CommunicationChannelEmailId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelEmailId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropColumn(
                name: "CommunicationChannelEmailId",
                table: "tblTcAlertTemplates");
        }
    }
}
