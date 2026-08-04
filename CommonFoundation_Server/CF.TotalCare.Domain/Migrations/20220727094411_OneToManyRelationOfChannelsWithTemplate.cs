using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class OneToManyRelationOfChannelsWithTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CommunicationChannelId",
                table: "tblTcAlertTemplates",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannels_CommunicationChannelId",
                table: "tblTcAlertTemplates",
                column: "CommunicationChannelId",
                principalTable: "tblTcCommunicationChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTcAlertTemplates_tblTcCommunicationChannels_CommunicationChannelId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropIndex(
                name: "IX_tblTcAlertTemplates_CommunicationChannelId",
                table: "tblTcAlertTemplates");

            migrationBuilder.DropColumn(
                name: "CommunicationChannelId",
                table: "tblTcAlertTemplates");
        }
    }
}
