using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateOriginalcodeToCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [screenColumns] set ColumnName = 'code' where ColumnName = 'originacode' and ScreenId = 28

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
