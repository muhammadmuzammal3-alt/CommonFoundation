using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateglobalcodeToglobalCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'globalMessage.globalCode' where ColumnName = 'globalMessage.globalCode' and ScreenId = 28

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
