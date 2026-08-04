using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdatingDataSourceName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'dataSourceName' where ColumnName = 'dataSource.dataSourceName' and ScreenId = 32
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
