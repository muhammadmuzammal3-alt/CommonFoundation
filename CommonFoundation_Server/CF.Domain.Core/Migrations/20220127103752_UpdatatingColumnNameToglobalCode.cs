using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdatatingColumnNameToglobalCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'globalCode' where ColumnName = 'globalcode' and ScreenId = 25

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
