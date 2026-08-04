using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class OneToManyRelationOfChannelVIBERWithTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelVIBERId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelVIBERs_CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelVIBERId",
                principalTable: "tblTcCommunicationChannelVIBERs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannelVIBERs_CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropColumn(
                name: "CommunicationChannelVIBERId",
                table: "tblTcAlertTemplates");
        }
    }
}
