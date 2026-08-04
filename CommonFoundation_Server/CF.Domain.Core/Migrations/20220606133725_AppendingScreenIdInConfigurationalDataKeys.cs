using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AppendingScreenIdInConfigurationalDataKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
               Update [CommonFoundation].[dbo].[tblCommonLocalizations] Set [Key]= CONCAT([Key], '_',[ScreenId]) where [IsConfigurationalData] = 1 
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
