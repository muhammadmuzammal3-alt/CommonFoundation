using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedTotalCareScreens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[Screens] ON 
                GO
                INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) 
                VALUES (23, N'consoles', 1, 0, 0, 3),
                        (24, N'all_messages', 1, 0, 0, 3),
                        (25, N'global_messages', 1, 0, 0, 3),
                        (26, N'global_categories', 1, 0, 0, 3),
                        (27, N'catalogue_configuration', 1, 0, 0, 3),
                        (28, N'catalogue_message_configuration', 1, 0, 0, 3)
                GO
                SET IDENTITY_INSERT [dbo].[Screens] OFF
                GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
