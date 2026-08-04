using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedExistingConfigurationData1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
--Delete existing Configurational data
delete from tblCommonLocalizations where IsConfigurationalData = 1

-- Peripheral Types
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.[Name], t.[Name], '', '', 1, 0, 0, 1, 8 --ScreenId 
from tblCommonPeripheralsTypes t

-- Organization Types
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.[Name], t.[Name], '', '', 1, 0, 0, 1, 14 --ScreenId 
from tblCommonOrganizationType t

-- Global Messages (Total Care database)
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 25 --ScreenId 
from [TotalCare].dbo.tblTCGlobalMessages t

-- Global Categories (Total Care database)
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 26 --ScreenId 
from [TotalCare].dbo.tblTCGlobalCategories t

-- Report Upload (Report Name, Menu Name, Report Description)
-- Report Name
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.ReportName, t.ReportName, '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t

-- Menu Name
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.ReportMenuName, t.ReportMenuName, '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t

-- Report Description
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select t.[Description], t.[Description], '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
