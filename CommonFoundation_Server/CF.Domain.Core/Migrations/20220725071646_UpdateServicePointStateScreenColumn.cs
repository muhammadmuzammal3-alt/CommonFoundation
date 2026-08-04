using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateServicePointStateScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'isActivated' where ColumnName = 'state' and [ScreenId] = 20
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
