using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateDataSourceName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"update ReportUILabel set DataSourceName = 'LocalDb'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
