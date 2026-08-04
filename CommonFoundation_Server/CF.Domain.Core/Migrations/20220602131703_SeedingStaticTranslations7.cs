using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [tblCommonLocalizations] set [Key] = 'current_week' where [Key] = 'CURRENT_WEEK' 
update [tblCommonLocalizations] set [Key] = 'previous_week' where [Key] = 'PREVIOUS_WEEK' 
update [tblCommonLocalizations] set [Key] = 'current_month' where [Key] = 'CURRENT_MONTH' 
update [tblCommonLocalizations] set [Key] = 'previous_month' where [Key] = 'PREVIOUS_MONTH' 
update [tblCommonLocalizations] set [Key] = 'current_year' where [Key] = 'CURRENT_YEAR' 
update [tblCommonLocalizations] set [Key] = 'previous_year' where [Key] = 'PREVIOUS_YEAR' 
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
