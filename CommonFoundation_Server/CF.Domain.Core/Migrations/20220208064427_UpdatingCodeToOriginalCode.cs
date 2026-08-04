using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdatingCodeToOriginalCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'originalCode' where ColumnName = 'code' and ScreenId = 28

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
