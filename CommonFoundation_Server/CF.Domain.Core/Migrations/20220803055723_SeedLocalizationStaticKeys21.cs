using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys21 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('default_template_not_deleted','The item(s) cannot be deleted as it is default template','','',1,0,0,0)

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
