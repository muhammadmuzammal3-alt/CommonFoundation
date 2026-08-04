using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class ResetConfigurationalSeededData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
--Delete existing Configurational data
delete from tblCommonLocalizations where IsConfigurationalData = 1

-- Peripheral Types
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_8', t.[Name], '', '', 1, 0, 0, 1, 8 --ScreenId 
from tblCommonPeripheralsTypes t

-- Organization Types
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_14', t.[Name], '', '', 1, 0, 0, 1, 14 --ScreenId 
from tblCommonOrganizationType t

-- Global Messages (Total Care database)
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_25', t.[Description], '', '', 1, 0, 0, 1, 25 --ScreenId 
from [TotalCare].dbo.tblTCGlobalMessages t

-- Global Categories (Total Care database)
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_26', t.[Description], '', '', 1, 0, 0, 1, 26 --ScreenId 
from [TotalCare].dbo.tblTCGlobalCategories t

-- Report Upload (Report Name, Menu Name, Report Description)
-- Report Name
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_1_32', t.ReportName, '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t

-- Menu Name
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_2_32', t.ReportMenuName, '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t

-- Report Description
INSERT INTO tblCommonLocalizations
([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId])
select cast(t.[Id] as varchar) + '_3_32', t.[Description], '', '', 1, 0, 0, 1, 32 --ScreenId 
from Reports t
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
