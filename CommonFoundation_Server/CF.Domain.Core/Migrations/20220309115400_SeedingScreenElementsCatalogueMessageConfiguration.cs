using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsCatalogueMessageConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(423, N'btn_add', 28, 1, 0, 0),
(424, N'btn_filter', 28, 1, 0, 0),
(425, N'btn_submit', 28, 1, 0, 0),
(426, N'field_code', 28, 1, 0, 0),
(427, N'field_isActive', 28, 1, 0, 0),
(428, N'field_description', 28, 1, 0, 0),
(429, N'field_global_message', 28, 1, 0, 0),
(430, N'field_catalogue_configuration', 28, 1, 0, 0),
(431, N'grid_global_messages', 28, 1, 0, 0),
(432, N'btn_delete_global_messages', 28, 1, 0, 0),
(433, N'btn_add_global_messages', 28, 1, 0, 0),
(434, N'grid', 28, 1, 0, 0),
(435, N'grid_delete', 28, 1, 0, 0),
(436, N'grid_edit', 28, 1, 0, 0),
(437, N'grid_export_excel', 28, 1, 0, 0),
(438, N'grid_export_pdf', 28, 1, 0, 0),
(439, N'grid_export_csv', 28, 1, 0, 0)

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
