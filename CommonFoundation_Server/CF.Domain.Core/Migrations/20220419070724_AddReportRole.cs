using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddReportRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UILabel",
                table: "ReportUILabel",
                newName: "DataSource");

            migrationBuilder.AddColumn<string>(
                name: "XmlContent",
                table: "ReportUILabel",
                type: "xml",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "XmlContent",
                table: "ReportUILabel");

            migrationBuilder.RenameColumn(
                name: "DataSource",
                table: "ReportUILabel",
                newName: "UILabel");
        }
    }
}
