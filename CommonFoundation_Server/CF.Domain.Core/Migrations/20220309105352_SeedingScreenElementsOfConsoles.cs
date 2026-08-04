using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfConsoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(358, N'btn_add', 23, 1, 0, 0),
(359, N'btn_filter', 23, 1, 0, 0),
(360, N'btn_submit ', 23, 1, 0, 0),
(361, N'field_name', 23, 1, 0, 0),
(362, N'field_isActive', 23, 1, 0, 0),
(363, N'field_description', 23, 1, 0, 0),
(364, N'field_view_type', 23, 1, 0, 0),
(365, N'field_color', 23, 1, 0, 0),
(366, N'field_add_to_dashboard', 23, 1, 0, 0),
(367, N'field_operational_status', 23, 1, 0, 0),
(368, N'grid', 23, 1, 0, 0),
(369, N'grid_delete', 23, 1, 0, 0),
(370, N'grid_edit', 23, 1, 0, 0),
(371, N'grid_export_excel', 23, 1, 0, 0),
(372, N'grid_export_pdf', 23, 1, 0, 0),
(373, N'grid_export_csv', 23, 1, 0, 0),
(374, N'grid_duplicate', 23, 1, 0, 0),
(375, N'btn_add_global_messages', 23, 1, 0, 0),
(376, N'btn_delete_global_messages', 23, 1, 0, 0),
(377, N'grid_global_Messages', 23, 1, 0, 0),
(378, N'btn_add_location', 23, 1, 0, 0),
(379, N'btn_delete_location', 23, 1, 0, 0),
(380, N'grid_locations', 23, 1, 0, 0),
(381, N'btn_add_service_groups', 23, 1, 0, 0),
(382, N'btn_delete_service_groups', 23, 1, 0, 0),
(383, N'grid_service_groups', 23, 1, 0, 0),
(384, N'btn_add_service_points', 23, 1, 0, 0),
(385, N'btn_delete_service_points', 23, 1, 0, 0),
(386, N'grid_service_poi+A33:A51nts', 23, 1, 0, 0)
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
