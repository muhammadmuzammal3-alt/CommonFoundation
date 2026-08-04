using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedLocalizationStaticKeys30 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('vendors','Vendors','','',1,0,0,0,46)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('vendor','Vendor','','',1,0,0,0,46)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('vendors_name','Name','','',1,0,0,0,46)
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) values('vendors_code','Code','','',1,0,0,0,46)


");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
