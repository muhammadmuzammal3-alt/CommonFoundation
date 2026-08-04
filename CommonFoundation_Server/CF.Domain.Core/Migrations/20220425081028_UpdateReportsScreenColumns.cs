using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateReportsScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed column names
            migrationBuilder.Sql(@"
                            update [screenColumns] set ColumnName = 'reportName' where ColumnName = 'report_name' and ScreenId = 32
                            update [screenColumns] set ColumnName = 'dataSource' where ColumnName = 'data_source' and ScreenId = 32
                                        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
