using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateDataSourceToDataSourceDotDataSourceNameInReportsScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed column name
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'dataSource.dataSourceName' where ColumnName = 'dataSource' and ScreenId = 32
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
