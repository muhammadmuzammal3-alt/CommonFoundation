using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdatingMachinedotnameInScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'machine.serialNumber' where ColumnName = 'machine.name' and ScreenId = 29
                    update [screenColumns] set ColumnName = 'machine.serialNumber' where ColumnName = 'machine.name' and ScreenId = 20

             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
