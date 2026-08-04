using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfAllMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(387, N'btn_filter ', 24, 1, 0, 0),
(388, N' btn_submit', 24, 1, 0, 0),
(389, N'field_comment', 24, 1, 0, 0),
(390, N' grid', 24, 1, 0, 0),
(391, N'grid_add_button ', 24, 1, 0, 0),
(392, N' grid_export_excel', 24, 1, 0, 0),
(393, N' grid_export_pdf', 24, 1, 0, 0),
(394, N' grid_export_csv', 24, 1, 0, 0)

GO
SET IDENTITY_INSERT [dbo].[ScreenElements] OFF
GO

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
