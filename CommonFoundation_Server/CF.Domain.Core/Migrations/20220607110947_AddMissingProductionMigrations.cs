using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddMissingProductionMigrations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
exec sp_executesql N'
  update [Screens] set ScreenName = ''tc_service_points'', [ApplicationId] = 3 where ScreenName = ''tc_dashboard'' and Id = 29'

if not exists (select * from Screens s where s.id = 30)
begin
 SET IDENTITY_INSERT [dbo].[Screens] ON 
                INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                VALUES (30, N'tc_dashboard', 1, 0, 0, 3)
                SET IDENTITY_INSERT [dbo].[Screens] OFF
end

if not exists (select * from ScreenColumns where id = 112)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(112, 29, N'holidayProfile.name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns where id = 113)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(113, 29, N'location.name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns where id = 114)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(114, 29, N'workingSchedule.name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns where id = 115)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(115, 29, N'inactivationReason.name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns where id = 116)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(116, 29, N'machine.name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if exists (select * from ScreenColumns where id = 102)
begin
-- Update Message Catalogue Screen Columns
update [dbo].[ScreenColumns] set [ScreenId] = 29 where [Id] = 102 
end


if not exists (select * from ScreenColumns sc where sc.id = 117)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(117, 29, N'name', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns sc where sc.id = 118)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(118, 29, N'code', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns sc where sc.id = 119)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(119, 29, N'ipAddress', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns sc where sc.id = 120)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(120, 29, N'computerName', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns sc where sc.id = 121)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(121, 29, N'activationDate', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

if not exists (select * from ScreenColumns sc where sc.id = 122)
begin
SET IDENTITY_INSERT [dbo].[ScreenColumns] ON
INSERT [dbo].[ScreenColumns] ([Id], [ScreenId], [ColumnName], [IsActive], [CreatedAt], [UpdatedAt], [DefaultOrder], [DefaultVisibility]) VALUES 
(122, 29, N'inactivationDate', 1, 0, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[ScreenColumns] OFF
end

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
