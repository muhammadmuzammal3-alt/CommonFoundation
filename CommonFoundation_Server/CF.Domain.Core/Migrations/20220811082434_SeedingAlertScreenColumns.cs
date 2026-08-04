using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingAlertScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(225, 44, N'isAlertActive', 1, 0, 0, 0, 1),
(226, 44, N'code', 1, 0, 0, 0, 1),
(227, 44, N'description', 1, 0, 0, 0, 1),
(228, 44, N'organizations.name', 1, 0, 0, 0, 1),
(229, 44, N'sendNotification', 1, 0, 0, 0, 1),
(230, 44, N'enableReminder', 1, 0, 0, 0, 1)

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
