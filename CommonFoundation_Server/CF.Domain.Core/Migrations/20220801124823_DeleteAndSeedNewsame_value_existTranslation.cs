using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class DeleteAndSeedNewsame_value_existTranslation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
if not exists (select * from tblCommonLocalizations WHERE [Key] = 'same_value_exist')
begin
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData], [ScreenId]) 
values('same_value_exist','Thousands and decimal separator cannot be same','','',1,0,0,0,6)
end
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
