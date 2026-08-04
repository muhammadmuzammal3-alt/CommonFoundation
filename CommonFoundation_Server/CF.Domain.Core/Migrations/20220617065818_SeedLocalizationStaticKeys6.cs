using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys6 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('downtime_categories_list', 'Downtime Categories List', '', '',1,0,0,0)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('downtime_category_list', 'Downtime Category List', '', '',1,0,0,0)
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('downtime_category', 'Downtime Category', '', '',1,0,0,0)
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
