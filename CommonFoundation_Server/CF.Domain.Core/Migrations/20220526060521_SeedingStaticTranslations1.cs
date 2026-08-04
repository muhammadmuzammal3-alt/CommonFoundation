using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations1 : Migration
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
            ('translation','Translation','Μετάφραση',1,0,0,0),
            ('translations','Translations','Μεταφράσεις',1,0,0,0),
            ('english', 'English', 'Αγγλικά', 1, 0, 0, 0),
            ('greek', 'Greek', 'Ελληνικά', 1, 0, 0, 0),
            ('spanish', 'Spanish', 'Ισπανικά', 1, 0, 0, 0)
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
