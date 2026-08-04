using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingStaticTranslations4 : Migration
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
            ('configurational_data_field','contain only letters, numbers and spaces','περιέχει μόνο γράμματα, αριθμούς και κενά',1,0,0,0)
                            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
