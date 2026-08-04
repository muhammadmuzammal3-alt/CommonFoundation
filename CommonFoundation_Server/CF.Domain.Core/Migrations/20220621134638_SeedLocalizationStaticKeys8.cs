using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys8 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
values('downtime_message_lists_global_category', 'Global Category', '', '',1,0,0,0,38)

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
