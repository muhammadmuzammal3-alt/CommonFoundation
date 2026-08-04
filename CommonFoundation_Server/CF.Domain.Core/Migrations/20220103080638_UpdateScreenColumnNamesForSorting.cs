using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class UpdateScreenColumnNamesForSorting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                update [dbo].[ScreenColumns] set ColumnName = REPLACE(ColumnName, '_', '.')
                update [dbo].[ColumnPreferences] set ColumnName = REPLACE(ColumnName, '_', '.')
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
