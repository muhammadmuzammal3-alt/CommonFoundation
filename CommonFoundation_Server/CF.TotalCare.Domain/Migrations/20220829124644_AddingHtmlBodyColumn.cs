using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingHtmlBodyColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelVIBERs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelSMSs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelEmails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelVIBERs");

            migrationBuilder.DropColumn(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelSMSs");

            migrationBuilder.DropColumn(
                name: "HtmlBody",
                table: "tblTcCommunicationChannelEmails");
        }
    }
}
