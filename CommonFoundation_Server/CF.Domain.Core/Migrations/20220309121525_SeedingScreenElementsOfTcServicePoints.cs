using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingScreenElementsOfTcServicePoints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenElements] ON
GO
INSERT [dbo].[ScreenElements] ([Id], [ScreenElementName], [ScreenId], [IsActive], [CreatedAt], [UpdatedAt]) VALUES 
(440, N'btn_add', 29, 1, 0, 0),
(441, N'btn_filter', 29, 1, 0, 0),
(442, N'btn_submit', 29, 1, 0, 0),
(443, N'field_name', 29, 1, 0, 0),
(444, N'field_code', 29, 1, 0, 0),
(445, N'field_ip_address', 29, 1, 0, 0),
(446, N'field_computer_name', 29, 1, 0, 0),
(447, N'field_activation_date', 29, 1, 0, 0),
(448, N'field_locationId', 29, 1, 0, 0),
(449, N'field_workingScheduleId', 29, 1, 0, 0),
(450, N'field_inactivation_date', 29, 1, 0, 0),
(451, N'field_holidayProfileId', 29, 1, 0, 0),
(452, N'field_isActive', 29, 1, 0, 0),
(453, N'field_machineId', 29, 1, 0, 0),
(454, N'field_inactivation_reasonId', 29, 1, 0, 0),
(455, N'grid', 29, 1, 0, 0),
(456, N'dropdown_edit', 29, 1, 0, 0),
(457, N'grid_edit', 29, 1, 0, 0),
(458, N'grid_export_excel', 29, 1, 0, 0),
(459, N'grid_export_pdf', 29, 1, 0, 0),
(460, N'btn_add_service_group', 29, 1, 0, 0),
(461, N'btn_delete_service_group', 29, 1, 0, 0),
(462, N'grid_service_group', 29, 1, 0, 0),
(463, N'grid_export_csv', 29, 1, 0, 0)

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
