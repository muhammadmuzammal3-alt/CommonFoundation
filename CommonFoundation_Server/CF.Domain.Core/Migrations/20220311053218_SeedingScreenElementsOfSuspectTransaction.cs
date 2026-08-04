using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfSuspectTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(464, N'btn_filter', 21, 1, 0, 0),
(465, N'action_manually_closed ', 21, 1, 0, 0),
(466, N' action_repost', 21, 1, 0, 0),
(467, N'grid', 21, 1, 0, 0),
(468, N'  grid_export_csv', 21, 1, 0, 0),
(469, N'grid_export_excel', 21, 1, 0, 0)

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
