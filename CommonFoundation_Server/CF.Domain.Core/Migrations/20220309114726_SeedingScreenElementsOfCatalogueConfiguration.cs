using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfCatalogueConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(411, N'btn_add', 27, 1, 0, 0),
(412, N'btn_filter', 27, 1, 0, 0),
(413, N'btn_submit', 27, 1, 0, 0),
(414, N'field_name', 27, 1, 0, 0),
(415, N'field_isActive', 27, 1, 0, 0),
(416, N'field_description', 27, 1, 0, 0),
(417, N'grid_export_csv ', 27, 1, 0, 0),
(418, N'grid', 27, 1, 0, 0),
(419, N'grid_delete', 27, 1, 0, 0),
(420, N'grid_edit', 27, 1, 0, 0),
(421, N'grid_export_excel', 27, 1, 0, 0),
(422, N'grid_export_pdf', 27, 1, 0, 0)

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
