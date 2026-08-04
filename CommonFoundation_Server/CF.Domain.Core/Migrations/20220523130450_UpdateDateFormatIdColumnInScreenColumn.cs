using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateDateFormatIdColumnInScreenColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'dateFormat.format' where ColumnName = 'dateFormatId' and ScreenId = 6

             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
