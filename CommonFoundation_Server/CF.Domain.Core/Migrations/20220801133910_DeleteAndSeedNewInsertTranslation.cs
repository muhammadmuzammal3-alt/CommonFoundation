using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class DeleteAndSeedNewInsertTranslation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

if not exists (select * from tblCommonLocalizations WHERE [Key] = 'insert')
begin
INSERT INTO tblCommonLocalizations ([Key], [English], [Greek], [Spanish], [IsActive], [CreatedAt], [UpdatedAt], [IsConfigurationalData]) 
values('insert','Insert','','',1,0,0,0)
end
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
