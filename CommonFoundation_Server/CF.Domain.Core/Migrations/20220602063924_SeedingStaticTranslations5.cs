using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update [tblCommonLocalizations] set [Key] = 'CURRENT_WEEK' where [Key] = 'currenT_WEEK' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_WEEK' where [Key] = 'previouS_WEEK' 
update [tblCommonLocalizations] set [Key] = 'CURRENT_MONTH' where [Key] = 'currenT_MONTH' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_MONTH' where [Key] = 'previouS_MONTH' 
update [tblCommonLocalizations] set [Key] = 'CURRENT_YEAR' where [Key] = 'currenT_YEAR' 
update [tblCommonLocalizations] set [Key] = 'PREVIOUS_YEAR' where [Key] = 'previouS_YEAR' 
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
