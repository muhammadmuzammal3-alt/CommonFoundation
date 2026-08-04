using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateScreenColumnsForServicesAndRules : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                            update [screenColumns] set ColumnName = 'serviceName' where ColumnName = 'serviceShortDescription' and ScreenId = 31
                            update [screenColumns] set ColumnName = 'isCritical' where ColumnName = 'critical' and ScreenId = 31
                                        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
