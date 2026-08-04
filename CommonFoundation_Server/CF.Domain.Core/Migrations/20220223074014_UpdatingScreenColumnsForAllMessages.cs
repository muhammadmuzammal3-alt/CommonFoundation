using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdatingScreenColumnsForAllMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'severity.name' where ColumnName = 'severity' and ScreenId = 24
update [screenColumns] set ColumnName = 'servicePoints.location.name' where ColumnName = 'servicePoints.location' and ScreenId = 24
update [screenColumns] set ColumnName = 'servicePoints.servicePointGroup.name' where ColumnName = 'servicePoints.servicePointGroup' and ScreenId = 24
DELETE FROM [screenColumns] WHERE ColumnName='servicePointId' and ScreenId = 24
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
