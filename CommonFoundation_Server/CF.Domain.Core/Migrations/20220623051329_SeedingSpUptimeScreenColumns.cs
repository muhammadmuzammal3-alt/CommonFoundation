using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingSpUptimeScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed screen columns
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(185, 39, N'workingSchedule.name', 1, 0, 0, 0, 1),
(186, 39, N'location.name', 1, 0, 0, 0, 1),
(187, 39, N'name', 1, 0, 0, 0, 1),
(188, 39, N'code', 1, 0, 0, 0, 1),
(189, 39, N'organization.name', 1, 0, 0, 0, 1),
(190, 39, N'expectedOperationTime', 1, 0, 0, 0, 1),
(191, 39, N'actualOperationTime', 1, 0, 0, 0, 1),
(192, 39, N'uptime', 1, 0, 0, 0, 1)
GO
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
GO

INSERT INTO [ColumnPreferences] ([UserId], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt])
SELECT 1, sc.ScreenId, sc.ColumnName, sc.IsActive, 0, 0
FROM [ScreenColumns] sc
where cast(sc.ScreenId as varchar) + '-' + sc.ColumnName not in (
	select cast(cp.ScreenId as varchar) + '-' + cp.ColumnName 
	from ColumnPreferences cp where cp.UserId = 1
) 
order by sc.ScreenId, sc.DefaultOrder
GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
