using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateMachineConfigScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                update [screenColumns] set ColumnName = 'config.name' where ColumnName = 'machineConfiguration.name' and ScreenId = 11
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
