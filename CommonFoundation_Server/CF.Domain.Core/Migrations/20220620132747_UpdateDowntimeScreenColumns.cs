using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateDowntimeScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    update [screenColumns] set ColumnName = 'downtimeMessageCategory.shortDescription' where ColumnName = 'downtimeCategoryList.shortDescription'
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
