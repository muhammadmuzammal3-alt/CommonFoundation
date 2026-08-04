using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfGlobalMessages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(395, N'btn_add', 25, 1, 0, 0),
(396, N'btn_filter', 25, 1, 0, 0),
(397, N'btn_submit', 25, 1, 0, 0),
(398, N'field_isActive', 25, 1, 0, 0),
(399, N'field_global_code', 25, 1, 0, 0),
(400, N'field_message_severity', 25, 1, 0, 0),
(401, N'field_color', 25, 1, 0, 0),
(402, N'field_message_type', 25, 1, 0, 0),
(403, N'field_description', 25, 1, 0, 0),
(404, N'dropdown_edit', 25, 1, 0, 0),
(405, N'grid', 25, 1, 0, 0),
(406, N'grid_delete', 25, 1, 0, 0),
(407, N'grid_edit', 25, 1, 0, 0),
(408, N'grid_export_excel', 25, 1, 0, 0),
(409, N'grid_export_pdf', 25, 1, 0, 0),
(410, N'grid_export_csv', 25, 1, 0, 0)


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
