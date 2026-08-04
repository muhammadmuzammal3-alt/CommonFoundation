using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class addDatasourceId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataSource",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<int>(
                name: "DataSourceId",
                table: "ReportUILabel",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataSourceId",
                table: "ReportUILabel");

            migrationBuilder.AddColumn<string>(
                name: "DataSource",
                table: "ReportUILabel",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
