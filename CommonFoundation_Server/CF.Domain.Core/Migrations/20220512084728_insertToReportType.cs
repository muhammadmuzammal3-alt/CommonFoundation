using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class insertToReportType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql(@"insert into ReportType ([Type], IsActive, CreatedAt, UpdatedAt) values ('Static Reports', 1, 0, 0) ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
