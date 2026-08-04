using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingAlertsTemplateScreenColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON 
GO
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(219, 43, N'code', 1, 0, 0, 0, 1),
(220, 43, N'shortDescription', 1, 0, 0, 0, 1),
(221, 43, N'longDescription', 1, 0, 0, 0, 1),
(222, 43, N'communicationChannel.name', 1, 0, 0, 0, 1),
(223, 43, N'organization.name', 1, 0, 0, 0, 1)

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
