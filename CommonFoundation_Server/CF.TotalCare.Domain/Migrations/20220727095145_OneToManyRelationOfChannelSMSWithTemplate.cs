using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class OneToManyRelationOfChannelSMSWithTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CommunicationChannelSMSId",
                table: "tblTcAlertTemplates",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelSMSId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelSMSId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelSMSs_CommunicationChannelSMSId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelSMSId",
                principalTable: "tblTcCommunicationChannelSMSs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelSMSs_CommunicationChannelSMSId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelSMSId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropColumn(
                name: "CommunicationChannelSMSId",
                table: "tblTcAlertTemplates");
        }
    }
}
