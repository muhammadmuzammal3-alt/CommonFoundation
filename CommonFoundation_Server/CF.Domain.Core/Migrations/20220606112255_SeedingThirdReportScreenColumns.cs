using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingThirdReportScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(166, 36, N'notProcessed', 1, 0, 0, 0, 1),
(167, 36, N'inProcess', 1, 0, 0, 0, 1),
(168, 36, N'canceledByUser', 1, 0, 0, 0, 1),
(169, 36, N'canceledByTimeout', 1, 0, 0, 0, 1),
(170, 36, N'waitForDelivery', 1, 0, 0, 0, 1),
(171, 36, N'completed', 1, 0, 0, 0, 1),
(172, 36, N'refused', 1, 0, 0, 0, 1),
(173, 36, N'unknown', 1, 0, 0, 0, 1),
(174, 36, N'network', 1, 0, 0, 0, 1)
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
