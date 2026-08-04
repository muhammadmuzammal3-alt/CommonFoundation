using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ChangeDataSourceIdToName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataSourceId",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<string>(
                name: "DataSourceName",
                table: "ReportUILabel",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataSourceName",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<int>(
                name: "DataSourceId",
                table: "ReportUILabel",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
