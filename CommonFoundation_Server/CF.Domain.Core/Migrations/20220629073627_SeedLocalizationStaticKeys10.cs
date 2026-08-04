using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys10 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO tblCommonLocalizations([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('service_points_or_sp_groups', 'SPs or SP Group(s)', '', '',1,0,0,0)
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
