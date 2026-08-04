using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT [CommonFoundation].[dbo].[tblCommonLocalizations] ([Key]
                              ,[English]
                              ,[Greek]
                              ,[IsActive]
                              ,[CreatedAt]
                              ,[UpdatedAt]
                              ,[IsConfigurationalData]) VALUES 
            ('decimal_separator','Decimal Separator','',1,0,0,0)
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
