using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations8 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [tblCommonLocalizations] set [Key] = 'CURRENT_WEEK' where [Key] = 'current_week' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_WEEK' where [Key] = 'previous_week' 
update [tblCommonLocalizations] set [Key] = 'CURRENT_MONTH' where [Key] = 'current_month' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_MONTH' where [Key] = 'previous_month' 
update [tblCommonLocalizations] set [Key] = 'CURRENT_YEAR' where [Key] = 'current_year' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_YEAR' where [Key] = 'previous_year' 
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
