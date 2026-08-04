using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingServicePointAvailabilityScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed screen columns
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(200, 41, N'code', 1, 0, 0, 0, 1),
(201, 41, N'name', 1, 0, 0, 0, 1),
(202, 41, N'serviceName', 1, 0, 0, 0, 1),
(203, 41, N'date', 1, 0, 0, 0, 1),
(204, 41, N'globalMessageCode', 1, 0, 0, 0, 1),
(205, 41, N'globalMessageDescription', 1, 0, 0, 0, 1),
(206, 41, N'downtimeCategory', 1, 0, 0, 0, 1),
(207, 41, N'expectedOperationTime', 1, 0, 0, 0, 1),
(208, 41, N'actualOperationTime', 1, 0, 0, 0, 1),
(209, 41, N'uptime', 1, 0, 0, 0, 1)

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
