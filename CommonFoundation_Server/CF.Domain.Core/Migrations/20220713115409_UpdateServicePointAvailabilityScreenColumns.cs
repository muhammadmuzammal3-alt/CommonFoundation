using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateServicePointAvailabilityScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'serviceWentDown' where ColumnName = 'expectedOperationTime' and [ScreenId] = 41
update [screenColumns] set ColumnName = 'serviceRestored' where ColumnName = 'actualOperationTime' and [ScreenId] = 41
update [screenColumns] set ColumnName = 'availability' where ColumnName = 'uptime' and [ScreenId] = 41
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
